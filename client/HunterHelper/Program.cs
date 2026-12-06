using System;
using System.IO;
using System.Windows.Forms;

namespace HunterHelper
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hunting.db");
                var db = new DatabaseHelper(path);
                bool logout;
                do
                {
                    string login;
                    using (var account = new AccountForm(db, path))
                    {
                        if (account.ShowDialog() != DialogResult.OK) return;
                        login = account.Login;
                    }
                    using (var main = new MainForm(db, path, login))
                    {
                        Application.Run(main);
                        logout = main.LogoutRequested;
                    }
                } while (logout);
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось открыть приложение. Распакуйте архив в папку с правом записи.\n\n" +
                    error.Message, "Охотничий помощник", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
