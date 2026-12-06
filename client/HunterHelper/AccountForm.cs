using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class AccountForm : Form
    {
        private readonly DatabaseHelper db;
        private readonly ProfileAccess previousAccess;
        private readonly DataRow account;
        private readonly bool changePassword;

        internal string Login { get; private set; }

        public AccountForm()
        {
            InitializeComponent();
        }

        internal AccountForm(DatabaseHelper db, string path, bool changePassword = false) : this()
        {
            this.db = db;
            this.changePassword = changePassword;
            previousAccess = new ProfileAccess(path + ".access");
            account = db.LocalAccount();
            bool registering = account == null;
            string title = registering ? "Регистрация" : changePassword ? "Смена пароля" : "Вход";
            FormStyle.ApplyIcon(this);
            Text = title + " · Охотничий помощник";
            subtitle.Text = title + " · локальный аккаунт";
            MaximizeBox = !changePassword;
            login.Visible = loginLabel.Visible = !changePassword;
            current.Visible = currentLabel.Visible = changePassword;
            confirmation.Visible = confirmationLabel.Visible = registering || changePassword;
            if (changePassword) passwordLabel.Text = "Новый пароль";
            else if (account != null) login.Text = (string)account["Login"];
            show.CheckedChanged += delegate
            {
                password.UseSystemPasswordChar = confirmation.UseSystemPasswordChar =
                    current.UseSystemPasswordChar = !show.Checked;
            };
            submit.Text = registering ? "Создать аккаунт" : changePassword ? "Сохранить" : "Войти";
            submit.Click += delegate { FormStyle.Try(this, Submit); };
            if (changePassword) ClientSize = new Size(528,375);
            else WindowState = FormWindowState.Maximized;
        }

        private void Submit()
        {
            status.Text="";
            string name=changePassword ? (string)account["Login"] : login.Text.Trim();
            if (account!=null && !changePassword)
            {
                if (!string.Equals(name,(string)account["Login"],StringComparison.OrdinalIgnoreCase) ||
                    !AccountPassword.Verify(password.Text,(byte[])account["Salt"],(byte[])account["PasswordHash"]))
                {
                    status.Text="Неверный логин или пароль.";
                    return;
                }
            }
            else
            {
                if (name.Length<3 || password.Text.Length<8 || password.Text!=confirmation.Text)
                {
                    status.Text="Логин от 3 символов. Одинаковые пароли от 8 символов.";
                    return;
                }
                if (changePassword)
                {
                    if (!AccountPassword.Verify(current.Text,(byte[])account["Salt"],(byte[])account["PasswordHash"]))
                    {
                        status.Text="Неверный текущий пароль.";
                        return;
                    }
                }
                else if (!previousAccess.Authorize(this)) return;

                var salt=new byte[16];
                using (var random=RandomNumberGenerator.Create()) random.GetBytes(salt);
                byte[] hash=AccountPassword.Hash(password.Text,salt);
                bool saved=changePassword
                    ? db.ChangeAccountPassword((byte[])account["PasswordHash"],salt,hash)
                    : db.RegisterAccount(name,salt,hash);
                if (!saved)
                {
                    status.Text="Настройки аккаунта изменились. Открой это окно заново.";
                    return;
                }
            }
            Login=name;
            DialogResult=DialogResult.OK;
        }
    }

    internal static class AccountPassword
    {
        internal static byte[] Hash(string password, byte[] salt)
        {
            using (var derive=new Rfc2898DeriveBytes(password,salt,210000,HashAlgorithmName.SHA256))
                return derive.GetBytes(32);
        }

        internal static bool Verify(string password, byte[] salt, byte[] expected)
        {
            byte[] actual=Hash(password,salt);
            int mismatch=0;
            for (int i=0;i<actual.Length;i++) mismatch |= actual[i]^expected[i];
            return mismatch==0;
        }
    }
}
