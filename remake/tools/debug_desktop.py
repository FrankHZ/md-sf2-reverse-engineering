"""Run a native Windows debug process on an unshown desktop."""

import ctypes
import os
import subprocess
import sys
import time
from ctypes import wintypes


def run_background(command, cwd, environment, stdout, stderr, *,
                   own_suspended=None, timeout=None, stop_event=None):
    """An optional owner borrows the suspended creation handle before any native code runs."""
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
        # Finite waits return to Python so Ctrl+C can stop our hidden process tree.
        while True:
            if own_suspended is not None:
                if stop_event.is_set():
                    raise InterruptedError("owned desktop process stopped")
                if time.monotonic() >= deadline:
                    raise TimeoutError("owned desktop process deadline")
            status = kernel.WaitForSingleObject(process.process, 100)
            if status == 0:
                break
            if status != 258:  # WAIT_TIMEOUT
                raise ctypes.WinError(ctypes.get_last_error())
        code = wintypes.DWORD()
        if not kernel.GetExitCodeProcess(process.process, ctypes.byref(code)):
            raise ctypes.WinError(ctypes.get_last_error())
        if job is not None:
            residual = job._active_processes() != 0 or any(
                kernel.WaitForSingleObject(handle, 0) != 0 for handle in job._descendant_handles.values())
            cleanup = job.cleanup_created_process(process.process, 3, 3)
            cleaned = True
            if residual or cleanup != "clean":
                raise RuntimeError(f"owned desktop exit: residual={residual}, cleanup={cleanup}")
        return code.value
    except BaseException as error:
        if own_suspended is not None:
            if job is not None and not cleaned:
                cleanup = job.cleanup_created_process(process.process, 3, 3)
                cleaned = True
                if cleanup != "clean":
                    error.add_note(f"owned desktop cleanup: {cleanup}")
            # Job success or failure must never substitute for the held process handle.
            if process.process and kernel.WaitForSingleObject(process.process, 0) == 258:
                if not kernel.TerminateProcess(process.process, 1):
                    error.add_note(f"TerminateProcess: WinError {ctypes.get_last_error()}")
                if kernel.WaitForSingleObject(process.process, 3000) != 0:
                    error.add_note("owned desktop process did not exit within reap deadline")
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
