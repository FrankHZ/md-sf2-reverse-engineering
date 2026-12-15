"""Run a native Windows debug process on an unshown desktop."""

import ctypes
import os
import subprocess
import sys
import time
from ctypes import wintypes


def run_background(command, cwd, environment, stdout, stderr, *,
                   on_start=None, own_suspended=None, timeout=None, stop_event=None, exit_evidence=None):
    """Borrow a suspended root; optionally retain owned exit snapshots in a caller dict.

    Snapshots distinguish natural completion from cleanup, including on exceptions.
    Only the root and handles already held by the owner have per-process evidence;
    a Job count never identifies an unheld child or supplies its exit code.
    """
    import msvcrt

    if own_suspended is not None and (timeout is None or timeout <= 0 or stop_event is None):
        raise ValueError("owned desktop launch requires a positive timeout and stop event")
    deadline = time.monotonic() + timeout if own_suspended is not None else None

    class StartupInfo(ctypes.Structure):
        _fields_ = [
            ("cb", wintypes.DWORD),
            ("reserved", wintypes.LPWSTR),
            ("desktop", wintypes.LPWSTR),
            ("title", wintypes.LPWSTR),
            ("x", wintypes.DWORD),
            ("y", wintypes.DWORD),
            ("width", wintypes.DWORD),
            ("height", wintypes.DWORD),
            ("charsX", wintypes.DWORD),
            ("charsY", wintypes.DWORD),
            ("fill", wintypes.DWORD),
            ("flags", wintypes.DWORD),
            ("show", wintypes.WORD),
            ("reservedSize", wintypes.WORD),
            ("reservedBytes", ctypes.POINTER(ctypes.c_byte)),
            ("stdin", wintypes.HANDLE),
            ("stdout", wintypes.HANDLE),
            ("stderr", wintypes.HANDLE),
        ]

    class ProcessInfo(ctypes.Structure):
        _fields_ = [
            ("process", wintypes.HANDLE),
            ("thread", wintypes.HANDLE),
            ("pid", wintypes.DWORD),
            ("threadId", wintypes.DWORD),
        ]

    user = ctypes.WinDLL("user32", use_last_error=True)
    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    user.CreateDesktopW.argtypes = [
        wintypes.LPCWSTR,
        ctypes.c_void_p,
        ctypes.c_void_p,
        wintypes.DWORD,
        wintypes.DWORD,
        ctypes.c_void_p,
    ]
    user.CreateDesktopW.restype = wintypes.HANDLE
    user.CloseDesktop.argtypes = [wintypes.HANDLE]
    user.CloseDesktop.restype = wintypes.BOOL
    kernel.CreateProcessW.argtypes = [
        wintypes.LPCWSTR,
        wintypes.LPWSTR,
        ctypes.c_void_p,
        ctypes.c_void_p,
        wintypes.BOOL,
        wintypes.DWORD,
        ctypes.c_void_p,
        wintypes.LPCWSTR,
        ctypes.POINTER(StartupInfo),
        ctypes.POINTER(ProcessInfo),
    ]
    kernel.CreateProcessW.restype = wintypes.BOOL
    kernel.WaitForSingleObject.argtypes = [wintypes.HANDLE, wintypes.DWORD]
    kernel.WaitForSingleObject.restype = wintypes.DWORD
    kernel.GetExitCodeProcess.argtypes = [wintypes.HANDLE, ctypes.POINTER(wintypes.DWORD)]
    kernel.GetExitCodeProcess.restype = wintypes.BOOL
    kernel.TerminateProcess.argtypes = [wintypes.HANDLE, wintypes.UINT]
    kernel.TerminateProcess.restype = wintypes.BOOL
    kernel.ResumeThread.argtypes = [wintypes.HANDLE]
    kernel.ResumeThread.restype = wintypes.DWORD
    kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    kernel.CloseHandle.restype = wintypes.BOOL
    name = f"sf2-debug-{os.getpid()}"
    if own_suspended is not None:
        name += f"-{time.monotonic_ns()}"
    desktop = user.CreateDesktopW(name, None, None, 0, 0x01FF, None)
    if not desktop:
        raise ctypes.WinError(ctypes.get_last_error())
    process = ProcessInfo()
    job = None
    cleaned = False
    evidence = exit_evidence if exit_evidence is not None else {}

    def snapshot(phase):
        rows = []
        errors = []
        held = {process.pid: process.process} if process.process else {}
        if job is not None:
            held.update(job._descendant_handles.copy())
        for pid, handle in held.items():
            status = kernel.WaitForSingleObject(handle, 0)
            row = {"pid": pid, "role": "root" if pid == process.pid else "held-child",
                   "signaled": status == 0, "exitCode": None}
            if status == 0:
                value = wintypes.DWORD()
                if kernel.GetExitCodeProcess(handle, ctypes.byref(value)):
                    row["exitCode"] = value.value
                    if phase == "natural":
                        evidence.setdefault("naturalExits", {}).setdefault(str(pid), dict(row))
                else:
                    errors.append(ctypes.WinError(ctypes.get_last_error()))
                    row["error"] = str(errors[-1])
            elif status != 258:
                errors.append(ctypes.WinError(ctypes.get_last_error()))
                row["error"] = str(errors[-1])
            rows.append(row)
        active = None
        if job is not None:
            try:
                active = job._active_processes()
            except OSError as error:
                errors.append(error)
        evidence[phase] = {"processes": rows, "jobActive": active,
                           "unheldChildExits": "Unknown", "errors": [str(e) for e in errors]}
        return rows, active, errors

    def cleanup_owned():
        nonlocal cleaned
        _, _, before_errors = snapshot("beforeCleanup")
        # One cleanup attempt; its exception must not discard the original failure.
        cleaned = True
        try:
            result = job.cleanup_created_process(process.process, 3, 3)
            evidence["cleanup"] = result
        finally:
            _, _, after_errors = snapshot("afterCleanup")
        if before_errors or after_errors:
            raise (before_errors + after_errors)[0]
        return result

    try:
        with open(os.devnull, "rb") as stdin:
            handles = [msvcrt.get_osfhandle(file.fileno()) for file in (stdin, stdout, stderr)]
            inherited = [os.get_handle_inheritable(handle) for handle in handles]
            for handle in handles:
                os.set_handle_inheritable(handle, True)
            try:
                startup = StartupInfo(
                    cb=ctypes.sizeof(StartupInfo),
                    desktop=name,
                    flags=0x100,
                    stdin=handles[0],
                    stdout=handles[1],
                    stderr=handles[2],
                )
                block = ctypes.create_unicode_buffer(
                    "\0".join(f"{key}={value}" for key, value in sorted(environment.items()))
                    + "\0\0"
                )
                line = ctypes.create_unicode_buffer(subprocess.list2cmdline(command))
                if not kernel.CreateProcessW(
                    command[0],
                    line,
                    None,
                    None,
                    True,
                    0x400 | 0x08000000 | (0x4 if own_suspended is not None else 0),
                    block,
                    str(cwd),
                    ctypes.byref(startup),
                    ctypes.byref(process),
                ):
                    raise ctypes.WinError(ctypes.get_last_error())
            finally:
                for handle, was_inherited in zip(handles, inherited):
                    os.set_handle_inheritable(handle, was_inherited if own_suspended is not None else False)
        if own_suspended is not None:
            job = own_suspended(process.process, process.pid)
            if job is None:
                raise RuntimeError("suspended process owner is required")
            if stop_event.is_set():
                raise InterruptedError("owned desktop launch stopped before resume")
            if time.monotonic() >= deadline:
                raise TimeoutError("owned desktop launch expired before resume")
            resumed = kernel.ResumeThread(process.thread)
            if resumed == 0xFFFFFFFF:
                raise ctypes.WinError(ctypes.get_last_error())
            if resumed != 1:
                raise RuntimeError(f"unexpected suspended thread count: {resumed}")
            if not kernel.CloseHandle(process.thread):
                raise ctypes.WinError(ctypes.get_last_error())
            process.thread = None
        if on_start is not None:
            on_start(process.pid)
        # Finite waits return to Python so Ctrl+C can stop our hidden process tree.
        while True:
            if own_suspended is not None:
                if stop_event.is_set():
                    raise InterruptedError("owned desktop process stopped")
                if time.monotonic() >= deadline:
                    raise TimeoutError("owned desktop process deadline")
            wait_ms = 100 if deadline is None else min(50, max(0, int((deadline - time.monotonic()) * 1000)))
            status = kernel.WaitForSingleObject(process.process, wait_ms)
            if status == 0:
                break
            if status != 258:  # WAIT_TIMEOUT
                raise ctypes.WinError(ctypes.get_last_error())
        if job is not None:
            # The entry process may finish before its children. Drain within the
            # original deadline, retaining evidence before any forced cleanup.
            while True:
                rows, active, errors = snapshot("natural")
                if errors:
                    raise errors[0]
                if stop_event.is_set():
                    raise InterruptedError("owned desktop drain stopped")
                remaining = deadline - time.monotonic()
                if remaining <= 0:
                    raise TimeoutError("owned desktop process deadline")
                if active == 0 and all(row["signaled"] for row in rows):
                    break
                stop_event.wait(min(0.05, remaining))
            root_code = next(row["exitCode"] for row in rows if row["role"] == "root")
            if any(row["exitCode"] != 0 for row in rows if row["role"] == "held-child"):
                raise RuntimeError("owned desktop child exited unsuccessfully")
            cleanup = cleanup_owned()
            if cleanup != "clean":
                raise RuntimeError(f"owned desktop cleanup: {cleanup}")
            return root_code
        code = wintypes.DWORD()
        if not kernel.GetExitCodeProcess(process.process, ctypes.byref(code)):
            raise ctypes.WinError(ctypes.get_last_error())
        return code.value
    except BaseException as error:
        if own_suspended is not None:
            if job is not None and not cleaned:
                try:
                    cleanup = cleanup_owned()
                    if cleanup != "clean":
                        error.add_note(f"owned desktop cleanup: {cleanup}")
                except BaseException as cleanup_error:
                    error.add_note(f"owned desktop cleanup: {cleanup_error}")
            elif job is None and process.process:
                snapshot("beforeCleanup")
            # Job success or failure must never substitute for the held process handle.
            if process.process and kernel.WaitForSingleObject(process.process, 0) == 258:
                if not kernel.TerminateProcess(process.process, 1):
                    error.add_note(f"TerminateProcess: WinError {ctypes.get_last_error()}")
                if kernel.WaitForSingleObject(process.process, 3000) != 0:
                    error.add_note("owned desktop process did not exit within reap deadline")
            if job is None and process.process:
                snapshot("afterCleanup")
        elif process.process and kernel.WaitForSingleObject(process.process, 0) != 0:
            subprocess.run(
                ["taskkill", "/PID", str(process.pid), "/T", "/F"],
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL,
                creationflags=subprocess.CREATE_NO_WINDOW,
                check=False,
            )
        raise
    finally:
        close_errors = []
        if job is not None:
            try:
                job.close()
            except OSError as error:
                close_errors.append(str(error))
        if process.thread:
            if not kernel.CloseHandle(process.thread):
                close_errors.append(f"thread CloseHandle: {ctypes.get_last_error()}")
        if process.process:
            if not kernel.CloseHandle(process.process):
                close_errors.append(f"process CloseHandle: {ctypes.get_last_error()}")
        if not user.CloseDesktop(desktop):
            close_errors.append(f"CloseDesktop: {ctypes.get_last_error()}")
        if own_suspended is not None and close_errors:
            message = "; ".join(close_errors)
            if (error := sys.exception()) is not None:
                error.add_note(message)
            else:
                raise RuntimeError(message)
