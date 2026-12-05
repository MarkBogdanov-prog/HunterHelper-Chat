"""UTF-8 terminal client for the room. Uses only the Python standard library."""
import argparse
import socket
import sys
import threading


def show(fields):
    kind, *data = fields
    if kind == "MEMBERS":
        return "В комнате: " + ", ".join(data)
    if kind == "UPDATE" and len(data) == 4:
        return f"Справочник: {data[3]} обновил {data[2]} ({data[0]}, версия {data[1]})"
    if kind == "FACT" and len(data) == 5:
        return f"{data[1]} · {data[3]}: {data[4]}"
    if kind in ("ASK", "CHAT") and len(data) == 2:
        return f"{data[0]}{' → боту' if kind == 'ASK' else ''}: {data[1]}"
    if kind in ("SYSTEM", "ERROR", "FAIL") and data:
        return data[-1]
    return ""


def receive(connection):
    with connection.makefile("r", encoding="utf-8") as messages:
        for line in messages:
            text = show(line.rstrip("\r\n").split("\t"))
            if text:
                print(text, flush=True)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("name", help="Имя в комнате")
    parser.add_argument("--host", default="127.0.0.1")
    parser.add_argument("--port", default=4781, type=int)
    args = parser.parse_args()
    with socket.create_connection((args.host, args.port)) as connection:
        thread = threading.Thread(target=receive, args=(connection,), daemon=True)
        thread.start()
        connection.sendall(f"войти {args.name}\n".encode("utf-8"))
        try:
            for line in sys.stdin:
                connection.sendall(line.encode("utf-8"))
                if line.strip() == "выйти":
                    break
        except (BrokenPipeError, ConnectionResetError, KeyboardInterrupt):
            pass
        finally:
            try:
                connection.shutdown(socket.SHUT_WR)
            except OSError:
                pass
            thread.join(timeout=2)


if __name__ == "__main__":
    main()
