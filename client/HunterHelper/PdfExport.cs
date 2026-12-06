using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Fonts;

namespace HunterHelper
{
    internal static class PdfExport
    {
        static PdfExport()
        {
            GlobalFontSettings.FontResolver = new EmbeddedFontResolver();
        }

        private sealed class EmbeddedFontResolver : IFontResolver
        {
            public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
            {
                return new FontResolverInfo(isBold ? "LiberationSans-Bold" : "LiberationSans-Regular");
            }

            public byte[] GetFont(string faceName)
            {
                using (var source = typeof(PdfExport).Assembly.GetManifestResourceStream("HunterHelper.Fonts." + faceName + ".ttf"))
                using (var buffer = new MemoryStream())
                {
                    if (source == null) throw new InvalidOperationException("Шрифт для PDF отсутствует в сборке.");
                    source.CopyTo(buffer);
                    return buffer.ToArray();
                }
            }
        }

        internal static void Save(string path, IList<string> lines, string totals)
        {
            string temp = Path.Combine(Path.GetDirectoryName(path), Guid.NewGuid().ToString("N") + ".pdf");
            try
            {
                using (var document = new PdfDocument())
                {
                    document.Info.Title = "Журнал трофеев";
                    var heading = new XFont("Liberation Sans", 16, XFontStyle.Bold, new XPdfFontOptions(PdfFontEncoding.Unicode));
                    var text = new XFont("Liberation Sans", 11, XFontStyle.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
                    int index = 0;
                    do
                    {
                        var page = document.AddPage();
                        page.Size = PdfSharp.PageSize.A4;
                        using (var graphics = XGraphics.FromPdfPage(page))
                        {
                            const int margin = 42;
                            const int lineHeight = 16;
                            double y = 55;
                            double width = page.Width.Point - 2 * margin;
                            graphics.DrawString("Журнал трофеев", heading, XBrushes.Black, margin, y);
                            y += 24;
                            graphics.DrawString(totals, text, XBrushes.Black, margin, y);
                            y += 26;
                            while (index < lines.Count)
                            {
                                var wrapped = Wrap(graphics, text, lines[index], width);
                                if (y + wrapped.Count * lineHeight > page.Height.Point - margin) break;
                                foreach (var line in wrapped)
                                {
                                    graphics.DrawString(line, text, XBrushes.Black, margin, y);
                                    y += lineHeight;
                                }
                                y += 6;
                                index++;
                            }
                            graphics.DrawString(document.PageCount.ToString(), text, XBrushes.Black, margin,
                                page.Height.Point - 24);
                        }
                    } while (index < lines.Count);
                    document.Save(temp);
                }
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        private static IList<string> Wrap(XGraphics graphics, XFont font, string value, double width)
        {
            var lines = new List<string>();
            string line = "";
            foreach (string word in value.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries))
            {
                string combined = line.Length == 0 ? word : line + " " + word;
                if (graphics.MeasureString(combined, font).Width <= width)
                {
                    line = combined;
                    continue;
                }
                if (line.Length > 0) lines.Add(line);
                line = "";
                foreach (char character in word)
                {
                    if (line.Length > 0 && graphics.MeasureString(line + character, font).Width > width)
                    {
                        lines.Add(line);
                        line = "";
                    }
                    line += character;
                }
            }
            if (line.Length > 0) lines.Add(line);
            return lines;
        }
    }
}
