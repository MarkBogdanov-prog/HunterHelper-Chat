using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HunterHelper
{
    internal sealed class RoomChat : IDisposable
    {
        private readonly TextBox address;
        private readonly TextBox nick;
        private readonly TextBox input;
        private readonly RichTextBox history;
        private readonly ListBox members;
        private readonly Label status;
        private readonly Button connect;
        private readonly Button send;
        private ChatSession current;
        private bool joined;

        internal RoomChat(TextBox address, TextBox nick, TextBox input, RichTextBox history,
            ListBox members, Label status, Button connect, Button send, string login)
        {
            this.address = address;
            this.nick = nick;
            this.input = input;
            this.history = history;
            this.members = members;
            this.status = status;
            this.connect = connect;
            this.send = send;
            SetInitialNick(login);
            connect.Click += async delegate { await ToggleConnection(); };
            send.Click += async delegate { await SendText(); };
            input.KeyDown += async delegate(object sender, KeyEventArgs args)
            {
                if (args.KeyCode != Keys.Enter) return;
                args.SuppressKeyPress = true;
                await SendText();
            };
            SetControls("Не подключено");
        }

        private void SetInitialNick(string login)
        {
            nick.Text = login.Length <= 32 && login.All(c => char.IsLetterOrDigit(c) || "_.-".Contains(c))
                ? login : "Гость";
        }

        private async Task ToggleConnection()
        {
            if (current != null)
            {
                Stop("Не подключено");
                return;
            }

            var destination = address.Text.Trim().Split(':');
            int port;
            if (destination.Length != 2 || string.IsNullOrWhiteSpace(destination[0]) ||
                !int.TryParse(destination[1], NumberStyles.None, CultureInfo.InvariantCulture, out port) ||
                port < 1 || port > 65535 || string.IsNullOrWhiteSpace(nick.Text))
            {
                status.Text = "Укажи адрес, порт и имя.";
                return;
            }

            var session = new ChatSession();
            current = session;
            SetControls("Подключение…");
            try
            {
                Task connection = session.Client.ConnectAsync(destination[0], port);
                if (await Task.WhenAny(connection, Task.Delay(5000)) != connection)
                {
                    // Observe a late socket error after the timeout has closed the client.
                    _ = connection.ContinueWith(task => { var ignored = task.Exception; },
                        TaskContinuationOptions.OnlyOnFaulted);
                    throw new IOException("Сервер не ответил за 5 секунд.");
                }
                await connection;
                if (current != session) return;
                session.OpenStreams();
                await session.WriteLine("войти " + nick.Text.Trim());
                while (current == session)
                {
                    string line = await session.Reader.ReadLineAsync();
                    if (current != session) return;
                    if (line == null) break;
                    HandleLine(line);
                }
                if (current == session) Stop("Сервер закрыл соединение.");
            }
            catch (Exception error) when (error is IOException || error is SocketException || error is ObjectDisposedException)
            {
                if (current == session) Stop("Соединение закрыто. " + error.Message);
            }
        }

        private async Task SendText()
        {
            var session = current;
            string text = input.Text.Trim();
            if (!joined || session == null || !send.Enabled || text.Length == 0) return;
            send.Enabled = false;
            try
            {
                await session.WriteLine(text);
                if (current == session && input.Text.Trim() == text) input.Clear();
            }
            catch (Exception error) when (error is IOException || error is SocketException || error is ObjectDisposedException)
            {
                if (current == session) Stop("Не удалось отправить сообщение.");
            }
            finally
            {
                if (current == session) send.Enabled = joined;
            }
        }

        internal static string DescribeEvent(string[] fields)
        {
            switch (fields[0])
            {
                case "CHAT": return fields.Length == 3 ? fields[1] + ": " + fields[2] : null;
                case "ASK": return fields.Length == 3 ? fields[1] + " → боту: " + fields[2] : null;
                case "UPDATE": return fields.Length == 5
                    ? "Справочник · " + fields[4] + " обновил «" + fields[3] + "» (" + fields[1] + ", версия " + fields[2] + ")." : null;
                case "FACT": return fields.Length == 6 ? fields[2] + " · " + fields[4] + ": " + fields[5] : null;
                case "FAIL": return fields.Length == 3 ? fields[2] : null;
                case "SYSTEM":
                case "ERROR": return fields.Length == 2 ? fields[1] : null;
                default: return null;
            }
        }

        private void HandleLine(string line)
        {
            string[] fields = line.Split('\t');
            if (fields[0] == "WELCOME")
            {
                joined = true;
                SetControls("Подключено");
            }
            else if (fields[0] == "MEMBERS")
            {
                members.Items.Clear();
                members.Items.AddRange(fields.Skip(1).ToArray());
            }
            else
            {
                string text = DescribeEvent(fields);
                if (text != null)
                {
                    if (history.TextLength > 90000) history.Text = history.Text.Substring(25000);
                    history.AppendText(text + Environment.NewLine);
                    history.SelectionStart = history.TextLength;
                    history.ScrollToCaret();
                }
                if (fields[0] == "ERROR" && !joined) Stop("Вход отклонён. Проверь имя.");
            }
        }

        private void SetControls(string message)
        {
            status.Text = message;
            connect.Text = current == null ? "Войти" : "Выйти";
            address.Enabled = nick.Enabled = current == null;
            input.Enabled = send.Enabled = joined;
        }

        private void Stop(string message)
        {
            var session = current;
            current = null;
            joined = false;
            session?.Dispose();
            members.Items.Clear();
            SetControls(message);
        }

        public void Dispose()
        {
            var session = current;
            current = null;
            session?.Dispose();
        }

        private sealed class ChatSession : IDisposable
        {
            internal readonly TcpClient Client = new TcpClient();
            internal StreamReader Reader;
            private StreamWriter writer;

            internal void OpenStreams()
            {
                Client.NoDelay = true;
                var stream = Client.GetStream();
                var utf8 = new UTF8Encoding(false);
                Reader = new StreamReader(stream, utf8, false, 1024, true);
                writer = new StreamWriter(stream, utf8, 1024, true) { AutoFlush = true, NewLine = "\n" };
            }

            internal Task WriteLine(string text)
            {
                return writer.WriteLineAsync(text);
            }

            public void Dispose()
            {
                Client.Close();
            }
        }
    }
}
