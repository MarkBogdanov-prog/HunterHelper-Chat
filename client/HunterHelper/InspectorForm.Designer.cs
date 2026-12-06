using System.Drawing;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class InspectorForm
    {
        private TextBox result;
        private FlowLayoutPanel bar;
        private Button openImage;
        private Button pasteImage;

        private void InitializeComponent()
        {
            result = new TextBox();
            bar = new FlowLayoutPanel();
            openImage = new Button();
            pasteImage = new Button();
            SuspendLayout();
            bar.SuspendLayout();
            this.ClientSize = new Size(650, 330);
            this.Font = new Font("Segoe UI", 11F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Text = "Считывание QR-кода";
            this.BackColor = Color.FromArgb(247, 248, 243);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(600, 330);
            result.Name = "result";
            result.Dock = DockStyle.Fill;
            result.Multiline = true;
            result.ReadOnly = true;
            result.ScrollBars = ScrollBars.Vertical;
            result.Text = "Открой PNG, JPG или BMP с QR-кодом. Программа покажет записанный в нём текст.";
            bar.Name = "bar";
            bar.Dock = DockStyle.Top;
            bar.AutoSize = true;
            bar.Padding = new Padding(8);
            bar.WrapContents = true;
            openImage.Name = "openImage";
            openImage.Text = "Открыть изображение";
            openImage.AutoSize = true;
            openImage.FlatStyle = FlatStyle.Flat;
            openImage.MinimumSize = new Size(0,38);
            pasteImage.Name = "pasteImage";
            pasteImage.Text = "Вставить изображение";
            pasteImage.AutoSize = true;
            pasteImage.FlatStyle = FlatStyle.Flat;
            pasteImage.MinimumSize = new Size(0,38);
            result.TabIndex = 0;
            this.Controls.Add(result);
            bar.TabIndex = 1;
            this.Controls.Add(bar);
            openImage.TabIndex = 0;
            bar.Controls.Add(openImage);
            pasteImage.TabIndex = 1;
            bar.Controls.Add(pasteImage);
            bar.ResumeLayout(false);
            bar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
