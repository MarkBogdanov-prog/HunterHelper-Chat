"""Launch the actual Clojure server and SWI-Prolog bot and test the wire protocol."""
import argparse
import contextlib
import os
from pathlib import Path
import queue
import socket
import subprocess
import threading
import time

ROOT = Path(__file__).resolve().parents[1]


@contextlib.contextmanager
def process(command, cwd):
    job = subprocess.Popen(command, cwd=cwd, stdout=subprocess.PIPE,
                           stderr=subprocess.STDOUT, text=True, encoding="utf-8", bufsize=1)
    output = queue.Queue()
    thread = threading.Thread(target=lambda: [output.put(line.rstrip()) for line in job.stdout], daemon=True)
    thread.start()
    try:
        yield job, output
    finally:
        job.terminate()
        try:
            job.wait(timeout=5)
        except subprocess.TimeoutExpired:
            job.kill()
            job.wait()
        thread.join(timeout=2)
        job.stdout.close()


def await_line(output, prefix, timeout=15):
    deadline = time.monotonic() + timeout
    seen = []
    while time.monotonic() < deadline:
        try:
            line = output.get(timeout=max(0.01, deadline - time.monotonic()))
        except queue.Empty:
            break
        if line.startswith(prefix):
            return line
        seen.append(line)
    raise AssertionError((prefix, seen))


class Peer:
    def __init__(self, port):
        self.socket = socket.create_connection(("127.0.0.1", port), timeout=8)
        self.reader = self.socket.makefile("r", encoding="utf-8")
        self.received = []

    def __enter__(self):
        return self

    def __exit__(self, *_):
        self.reader.close()
        self.socket.close()

    def send(self, command):
        self.socket.sendall((command + "\n").encode())

    def expect(self, prefix):
        while True:
            line = self.reader.readline()
            if not line:
                raise AssertionError(("unexpected EOF", prefix, self.received))
            self.received.append(line)
            if line.startswith(prefix):
                return line.rstrip("\r\n")


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--swipl", default="swipl")
    p.add_argument("--classpath", default=str(ROOT / "server" / "lib" / "*"))
    args = p.parse_args()
    cp = os.pathsep.join([args.classpath, str(ROOT / "server" / "src")])
    with process(["java", "-cp", cp, "clojure.main", "-m", "hunter-room.server", "0"], ROOT) as (_, server):
        port = int(await_line(server, "Hunter Room TCP").rsplit(":", 1)[1])
        with process([args.swipl, "-q", str(ROOT / "bot" / "bot.pl"), "--",
                      "127.0.0.1", str(port), "Старший егерь"], ROOT) as (_, bot):
            await_line(bot, "Бот подключён как Старший егерь")
            with Peer(port) as first, Peer(port) as second, Peer(port) as duplicate:
                first.send("войти Марк")
                first.expect("WELCOME\tМарк")
                second.send("войти Алекс")
                second.expect("WELCOME\tАлекс")
                duplicate.send("войти марк")
                duplicate.expect("ERROR\tЭто имя уже занято.")
                participants = first.expect("MEMBERS\tАлекс")
                assert participants.split("\t")[1:] == ["Алекс", "Марк", "Старший егерь"], participants

                first.send("Привет всем")
                first.expect("CHAT\tМарк\tПривет всем")
                second.expect("CHAT\tМарк\tПривет всем")

                first.send("бот, покажи повадки кабана")
                for peer in (first, second):
                    peer.expect("ASK\tМарк\tпокажи повадки кабана")
                    assert "Всеяден" in peer.expect("CHAT\tСтарший егерь\t@Марк")
                assert "[повадки]" in await_line(bot, "A*:")

                first.send("бот, расскажи о повадках кабана и укажи источник")
                assert "animaldiversity.org" in second.expect("CHAT\tСтарший егерь\t@Марк")
                assert "план [источник]" in await_line(bot, "A*:")

                second.send("обнови источник кабана: Учебный источник, редакция 2")
                first.expect("UPDATE\tКабан\t1\tисточник\tАлекс")
                second.expect("UPDATE\tКабан\t1\tисточник\tАлекс")
                first.send("бот, расскажи о повадках кабана и укажи источник")
                assert "Учебный источник, редакция 2" in second.expect("CHAT\tСтарший егерь\t@Марк")
                assert "план [обзор]" in await_line(bot, "A*:")

                second.send("обнови источник кабана: Учебный источник, редакция 2")
                second.expect("SYSTEM\tЗначение уже сохранено.")
                first.send("#17 покажи календарь кабана")
                first.expect("FACT\t17\tКабан\t1\tсезон\tОпубликованные")
                first.expect("FACT\t17\tКабан\t1\tисточник\tУчебный источник")
                first.expect("DONE\t17")
                first.send("расскажи прокабана")
                assert "Sus scrofa" in second.expect("CHAT\tСтарший егерь\t@Марк")
                first.send("сколько весит гаршнеп?")
                assert "40–75" in second.expect("CHAT\tСтарший егерь\t@Марк")
                first.send("егерь, покажи книгу гаршнепа")
                assert "с. 39" in second.expect("CHAT\tСтарший егерь\t@Марк")
                first.send("бот, покажи сезон гаршнепа")
                answer = second.expect("CHAT\tСтарший егерь\t@Марк")
                assert "01.09.2026–31.12.2026" in answer and "ККОООР" in answer
                # Consume all lines of a full response before another bot query.
                answer_prefix = "CHAT\tСтарший егерь\t@Марк"
                while "ОДОУ" not in answer:
                    answer = second.expect(answer_prefix)
                second.send("#29 покажи карточку гаршнепа")
                data = [second.expect("FACT\t29\tГаршнеп") for _ in range(10)]
                assert any("Имеретинская низменность" in line for line in data)
                assert any("62.19 и 62.21" in line for line in data)
                second.expect("DONE\t29")

                first.send("расскажи про MP-155")
                result = second.expect(answer_prefix)
                assert "МР-155" in result and ".pdf" in result
                first.send("егерь, какой калибр у Benelli M2?")
                assert "Калибр: 12, 20" in second.expect(answer_prefix)
                second.send("#30 покажи карточку CZ 557")
                weapon = [second.expect("FACT\t30\tCZ 557") for _ in range(6)]
                assert any("CZ-557-Owners-Manual.pdf" in line for line in weapon)
                second.expect("DONE\t30")

                second.send("покажи карточку кабана")
                for peer in (first, second):
                    peer.expect("ASK\tАлекс\tпокажи карточку кабана")
                    assert "Карточка: Кабан" in peer.expect("CHAT\tСтарший егерь\t@Алекс")

                first.send("покажи календарь кабана")
                for peer in (first, second):
                    peer.expect("ASK\tМарк\tпокажи календарь кабана")
                    assert "Учебный источник, редакция 2" in peer.expect(answer_prefix)
                assert not any(line.startswith("FACT\t30\t") for line in first.received)
                assert not any(line.startswith("FACT\t17\t") for line in second.received)

                second.send("выйти")
                assert first.expect("MEMBERS\tМарк\tСтарший егерь") == "MEMBERS\tМарк\tСтарший егерь"
    print("PASS: TCP, two clients, presence, STM publication, DCG, A* and refreshed Prolog facts")


if __name__ == "__main__":
    main()
