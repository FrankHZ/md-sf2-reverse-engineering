"""Operate one explicitly enabled SF2 debug instance over loopback TCP."""

import argparse
import json
import socket
from contextlib import contextmanager
from dataclasses import dataclass
from uuid import UUID


@dataclass(frozen=True)
class Identity:
    pid: int
    module: UUID
    launch: UUID
    exported: bool = False

    def check(self, hello):
        if hello.get("pid") != self.pid or hello.get("exported") is not self.exported:
            raise ValueError("wrong native process or export mode")
        if hello.get("module") != str(self.module):
            raise ValueError("wrong adapter module")
        if hello.get("verifiedLaunch") != str(self.launch):
            raise ValueError("wrong launch or unverified startup readers")


def add_identity(parser, *, required=True):
    parser.add_argument("--pid", type=int, required=required, help="owned native PID")
    parser.add_argument("--module", type=UUID, required=required, help="deployed adapter PE MVID")
    parser.add_argument("--launch", type=UUID, required=required, help="ID from the launcher")
    parser.add_argument("--exported", action="store_true", help="expect a relocated export")


def identity(args):
    if args.pid is None and args.module is None and args.launch is None and not args.exported:
        return None
    if not args.pid or args.pid < 0 or args.module is None or args.launch is None:
        raise ValueError("provide --pid, --module and --launch together")
    return Identity(args.pid, args.module, args.launch, args.exported)


class DebugClient:
    def __init__(self, connection, reader):
        self.connection = connection
        self.reader = reader
        self.read_only = True

    def request(self, command):
        if not command.isascii() or not command.isprintable() or len(command) > 64:
            raise ValueError("expected one printable ASCII command of at most 64 bytes")
        if self.read_only and command != "hello" and not command.startswith("observe "):
            raise ValueError("input requires --pid, --module and --launch")
        self.connection.sendall(command.encode("ascii") + b"\n")
        line = self.reader.readline(1024 * 1024 + 1)
        if not line.endswith(b"\n") or len(line) > 1024 * 1024:
            raise ConnectionError("incomplete or oversized debug reply")
        reply = json.loads(line)
        if not reply["ok"]:
            raise ValueError(reply["error"])
        return reply


@contextmanager
def connect(port, expected=None):
    with (
        socket.create_connection(("127.0.0.1", port), timeout=10) as connection,
        connection.makefile("rb") as reader,
    ):
        client = DebugClient(connection, reader)
        hello = client.request("hello")["data"]
        if not isinstance(hello, dict) or hello.get("version") != 2:
            raise ValueError("unsupported debug protocol version")
        if expected is not None:
            expected.check(hello)
            client.read_only = False
        yield client


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("port", type=int)
    parser.add_argument("commands", nargs="+", help='e.g. hello "menu confirm" "observe host"')
    add_identity(parser, required=False)
    args = parser.parse_args()
    try:
        with connect(args.port, identity(args)) as client:
            for command in args.commands:
                reply = client.request(command)
                print(json.dumps(reply))
    except (OSError, ValueError) as error:
        parser.exit(1, f"Debug request failed: {error}\n")


if __name__ == "__main__":
    main()
