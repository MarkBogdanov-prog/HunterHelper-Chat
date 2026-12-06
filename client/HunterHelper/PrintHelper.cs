using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HunterHelper
{
    internal static class PrintHelper
    {
        internal static void Qr(IWin32Window owner,Image image)
        {
            if (image==null) return;
            using (var document=new PrintDocument{DocumentName="QR-код профиля"})
            {
                document.PrintPage+=delegate(object sender,PrintPageEventArgs e) {
                    var bounds=e.MarginBounds;
                    int size=Math.Min(260,Math.Min(bounds.Width,bounds.Height));
                    e.Graphics.DrawImage(image,bounds.Left,bounds.Top,size,size);
                };
                ChoosePrinter(owner,document);
            }
        }

        internal static void Journal(IWin32Window owner,IList<string> lines,string totals)
        {
            using (var heading=new Font("Arial",16,FontStyle.Bold))
            using (var text=new Font("Arial",11))
            using (var document=new PrintDocument{DocumentName="Журнал трофеев"})
            {
                int index=0;
                document.PrintPage+=delegate(object sender,PrintPageEventArgs e) {
                    var bounds=e.MarginBounds;
                    float y=bounds.Top;
                    e.Graphics.DrawString("Журнал трофеев",heading,Brushes.Black,bounds.Left,y);
                    y+=heading.GetHeight(e.Graphics)+10;
                    e.Graphics.DrawString(totals,text,Brushes.Black,bounds.Left,y);
                    y+=text.GetHeight(e.Graphics)+12;
                    if (bounds.Width<50 || bounds.Bottom-y<text.GetHeight(e.Graphics))
                        throw new InvalidOperationException("Недостаточно места для печати. Проверь размер бумаги и поля.");
                    while (index<lines.Count)
                    {
                        float height=e.Graphics.MeasureString(lines[index],text,bounds.Width).Height+6;
                        if (height>bounds.Bottom-y && y>bounds.Top+heading.GetHeight(e.Graphics)+text.GetHeight(e.Graphics)+22)
                            break;
                        var line=new RectangleF(bounds.Left,y,bounds.Width,Math.Min(height,bounds.Bottom-y));
                        e.Graphics.DrawString(lines[index],text,Brushes.Black,line);
                        y+=height;
                        index++;
                    }
                    e.HasMorePages=index<lines.Count;
                };
                ChoosePrinter(owner,document);
            }
        }

        private static void ChoosePrinter(IWin32Window owner,PrintDocument document)
        {
            if (PrinterSettings.InstalledPrinters.Count==0)
                throw new InvalidOperationException("Добавь принтер в настройках Windows. Для пробы можно выбрать Microsoft Print to PDF.");
            using (var dialog=new PrintDialog{Document=document,UseEXDialog=true})
                if (dialog.ShowDialog(owner)==DialogResult.OK) document.Print();
        }
    }
}
