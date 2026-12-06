using System;
using System.Drawing;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;

namespace HunterHelper
{
    public sealed partial class InspectorForm : Form
    {
        public InspectorForm()
        {
            InitializeComponent();
            FormStyle.ApplyIcon(this);
            openImage.Click += delegate { FormStyle.Try(this, Open); };
            pasteImage.Click += delegate { FormStyle.Try(this, Paste); };
        }

        private void Paste()
        {
            using (var image = Clipboard.GetImage())
            {
                if (image == null) throw new InvalidOperationException("В буфере обмена нет изображения.");
                using (var bitmap = new Bitmap(image)) Read(bitmap);
            }
        }

        private void Open()
        {
            using (var dialog = new OpenFileDialog { Filter="Изображения|*.png;*.jpg;*.jpeg;*.bmp", CheckFileExists=true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                using (var bitmap = new Bitmap(dialog.FileName)) Read(bitmap);
            }
        }

        private void Read(Bitmap bitmap)
        {
            var reader = new BarcodeReader
            {
                AutoRotate=true,
                Options=new DecodingOptions { TryHarder=true, PossibleFormats=new[] { BarcodeFormat.QR_CODE } }
            };
            var decoded = reader.Decode(bitmap);
            result.Text = decoded == null ? "QR-код не распознан." :
                decoded.Text + Environment.NewLine + Environment.NewLine + "Подлинность документа не проверяется.";
        }
    }
}
