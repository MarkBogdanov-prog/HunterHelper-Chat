using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace HunterHelper
{
    internal sealed class ProfileAccess
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 210000;
        private readonly string path;

        internal ProfileAccess(string path)
        {
            this.path = path;
        }

        internal bool Authorize(IWin32Window owner)
        {
            if (!File.Exists(path)) return true;
            byte[] stored = File.ReadAllBytes(path);
            if (stored.Length != SaltSize + HashSize)
                throw new InvalidDataException("Файл настройки пароля повреждён.");
            string password = Prompt(owner, "Введите пароль");
            if (password == null) return false;
            var salt = new byte[SaltSize];
            Buffer.BlockCopy(stored, 0, salt, 0, SaltSize);
            byte[] hash = Hash(password, salt);
            int difference = 0;
            for (int i = 0; i < hash.Length; i++) difference |= hash[i] ^ stored[SaltSize + i];
            if (difference == 0) return true;
            MessageBox.Show(owner, "Неверный пароль.");
            return false;
        }

        private static byte[] Hash(string password, byte[] salt)
        {
            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations))
                return derive.GetBytes(HashSize);
        }

        private static string Prompt(IWin32Window owner, string title)
        {
            using (var dialog = new Form())
            {
                FormStyle.Setup(dialog, title, 440, 113);
                var input = new TextBox { Dock=DockStyle.Top, UseSystemPasswordChar=true, MaxLength=256 };
                var buttons = FormStyle.Bar();
                buttons.Dock = DockStyle.Bottom;
                var ok = FormStyle.Button("ОК", delegate { dialog.DialogResult=DialogResult.OK; });
                var cancel = FormStyle.Button("Отмена", delegate { dialog.DialogResult=DialogResult.Cancel; });
                buttons.Controls.AddRange(new Control[] { ok, cancel });
                dialog.Controls.Add(input);
                dialog.Controls.Add(buttons);
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                return dialog.ShowDialog(owner) == DialogResult.OK ? input.Text : null;
            }
        }
    }
}
