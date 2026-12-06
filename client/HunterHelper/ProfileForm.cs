using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QRCoder;

namespace HunterHelper
{
    public sealed partial class ProfileForm : Form
    {
        private readonly DatabaseHelper db;
        private DataRow saved;

        public ProfileForm()
        {
            InitializeComponent();
        }

        internal ProfileForm(DatabaseHelper db) : this()
        {
            this.db = db;
            FormStyle.ApplyIcon(this);
            issue.MaxDate = DateTime.Today;
            edit.Click += delegate { SetEdit(true); };
            save.Click += delegate { FormStyle.Try(this, Save); };
            showQr.Click += delegate { FormStyle.Try(this, ShowQr); };
            printQr.Click += delegate { FormStyle.Try(this, delegate { PrintHelper.Qr(this, qr.Image); }); };
            saveQr.Click += delegate { FormStyle.Try(this, SaveQr); };
            delete.Click += delegate { FormStyle.Try(this, DeleteProfile); };
            LoadProfile();
        }

        private void LoadProfile()
        {
            saved=db.Profile();
            if (saved!=null)
            {
                name.Text=(string)saved["FullName"];
                license.Text=(string)saved["LicenseNumber"];
                DateTime date=DateTime.ParseExact((string)saved["IssueDate"],DatabaseHelper.DateFormat,CultureInfo.InvariantCulture);
                issue.Value=date>issue.MaxDate ? issue.MaxDate : date;
                experience.Value=Convert.ToInt32(saved["Experience"]);
            }
            else
            {
                name.Clear();
                license.Clear();
                issue.Value=DateTime.Today;
                experience.Value=0;
            }
            SetEdit(saved==null);
        }

        private void SetEdit(bool enabled)
        {
            edit.Enabled=!enabled;
            name.ReadOnly=license.ReadOnly=!enabled;
            issue.Enabled=experience.Enabled=save.Enabled=enabled;
            delete.Enabled=saved!=null;
            showQr.Enabled=!enabled && saved!=null;
            ClearQr();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(license.Text))
            {
                MessageBox.Show(this,"Укажи ФИО и номер охотничьего билета.",Text);
                return;
            }
            long? id=saved==null ? (long?)null : Convert.ToInt64(saved["Id"]);
            db.SaveProfile(id,name.Text.Trim(),license.Text.Trim(),issue.Value,Decimal.ToInt32(experience.Value));
            LoadProfile();
        }

        private void SaveQr()
        {
            if (qr.Image == null) return;
            using (var dialog = new SaveFileDialog { Filter="PNG (*.png)|*.png", FileName="QR профиля.png" })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    qr.Image.Save(dialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
        }

        private void DeleteProfile()
        {
            if (saved == null) return;
            if (MessageBox.Show(this, "Удалить профиль и все связанные записи журнала трофеев?",
                "Удаление профиля", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            db.DeleteProfile(Convert.ToInt64(saved["Id"]));
            LoadProfile();
        }

        private void ShowQr()
        {
            if (saved==null) return;
            var date=DateTime.ParseExact((string)saved["IssueDate"],DatabaseHelper.DateFormat,CultureInfo.InvariantCulture);
            string payload="ФИО: "+saved["FullName"]+"\nНомер билета: "+saved["LicenseNumber"]+
                "\nДата выдачи: "+date.ToString(DatabaseHelper.DisplayDate,CultureInfo.InvariantCulture);
            // Encode the saved profile so the QR and the database always show the same values.
            using (var generator=new QRCodeGenerator())
            using (var data=generator.CreateQrCode(payload,QRCodeGenerator.ECCLevel.Q,true))
            using (var code=new QRCode(data))
            {
                var image=code.GetGraphic(8);
                ClearQr();
                qr.Image=image;
                printQr.Enabled=saveQr.Enabled=true;
            }
        }

        private void ClearQr()
        {
            var image=qr.Image;
            qr.Image=null;
            if (image!=null) image.Dispose();
            printQr.Enabled=saveQr.Enabled=false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ClearQr();
            base.Dispose(disposing);
        }
    }
}
