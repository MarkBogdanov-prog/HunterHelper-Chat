using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HunterHelper
{
    internal static class CatalogPhoto
    {
        private const string ResourcePrefix = "HunterHelper.Photos.";
        private static readonly Lazy<Dictionary<string, string[]>> Animals =
            new Lazy<Dictionary<string, string[]>>(() => Read("animals.tsv"));
        private static readonly Lazy<Dictionary<string, string[]>> Weapons =
            new Lazy<Dictionary<string, string[]>>(() => Read("weapons.tsv"));

        private static Dictionary<string, string[]> Read(string file)
        {
            var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            using (var stream = typeof(CatalogPhoto).Assembly.GetManifestResourceStream(ResourcePrefix + file))
            {
                if (stream == null) return result;
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] fields = line.Split('|');
                        if (fields.Length == 7) result.Add(fields[0], fields);
                    }
                }
            }
            return result;
        }

        internal static bool Add(Form form, string name, bool animal)
        {
            string[] entry;
            if (!(animal ? Animals : Weapons).Value.TryGetValue(name, out entry)) return false;
            Bitmap image;
            using (var stream = typeof(CatalogPhoto).Assembly.GetManifestResourceStream(ResourcePrefix + entry[1]))
            {
                if (stream == null) return false;
                using (var source = Image.FromStream(stream)) image = new Bitmap(source);
            }
            var panel = new TableLayoutPanel { Dock=DockStyle.Left, Width=355, Padding=new Padding(12),
                ColumnCount=1, RowCount=3, BackColor=FormStyle.Surface };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var preview = new PictureBox { Image=image, SizeMode=PictureBoxSizeMode.Zoom, Dock=DockStyle.Fill,
                BackColor=Color.White, AccessibleName=entry[2] };
            preview.Disposed += delegate { image.Dispose(); };
            var caption = new Label { Text=entry[2]+Environment.NewLine+entry[3]+" · "+entry[4],
                AutoSize=true, MaximumSize=new Size(326,0), Margin=new Padding(2,9,2,4) };
            panel.Controls.Add(preview,0,0);
            panel.Controls.Add(caption,0,1);
            var sourceLink = new LinkLabel
            {
                Text=string.IsNullOrWhiteSpace(entry[6]) ? "Источник фотографии" : "Источник фотографии и лицензия",
                AutoSize=true, Visible=!string.IsNullOrWhiteSpace(entry[5])
            };
            sourceLink.LinkClicked += delegate
            {
                FormStyle.Try(form,delegate
                {
                    Uri uri;
                    if (Uri.TryCreate(entry[5],UriKind.Absolute,out uri) && uri.Scheme==Uri.UriSchemeHttps)
                        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute=true });
                });
            };
            panel.Controls.Add(sourceLink,0,2);
            form.Controls.Add(panel);
            form.ClientSize=new Size(1060,600);
            form.MinimumSize=new Size(840,475);
            return true;
        }
    }
}
