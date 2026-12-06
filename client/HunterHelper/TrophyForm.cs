using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class TrophyForm : Form
    {
        private readonly DatabaseHelper db;
        private readonly long profile;
        private bool oldestFirst;

        public TrophyForm()
        {
            InitializeComponent();
        }

        internal TrophyForm(DatabaseHelper db, long profile) : this()
        {
            this.db = db;
            this.profile = profile;
            FormStyle.ApplyIcon(this);
            grid.Font = new Font(Font.FontFamily,12);
            add.Click += delegate
            {
                FormStyle.Try(this, delegate
                {
                    using (var form = new TrophyEntryForm(db, profile))
                        if (form.ShowDialog(this) == DialogResult.OK) RefreshRows();
                });
            };
            details.Click += delegate { FormStyle.Try(this, ShowDetails); };
            edit.Click += delegate { FormStyle.Try(this, Edit); };
            remove.Click += delegate { FormStyle.Try(this, Delete); };
            print.Click += delegate { FormStyle.Try(this, delegate { Print(false); }); };
            excel.Click += delegate { FormStyle.Try(this, ExportExcel); };
            pdf.Click += delegate { FormStyle.Try(this, delegate { Print(true); }); };
            applyDates.Click += delegate
            {
                if (from.Checked && to.Checked && from.Value.Date > to.Value.Date)
                {
                    MessageBox.Show(this, "Дата начала должна быть не позже даты окончания.", Text);
                    return;
                }
                FormStyle.Try(this, RefreshRows);
            };
            from.ValueChanged += delegate { FormStyle.Try(this, RefreshRows); };
            to.ValueChanged += delegate { FormStyle.Try(this, RefreshRows); };
            grid.ColumnHeaderMouseClick += delegate(object sender, DataGridViewCellMouseEventArgs e)
            {
                if (grid.Columns[e.ColumnIndex].Name != "Дата") return;
                oldestFirst = !oldestFirst;
                FormStyle.Try(this, RefreshRows);
            };
            from.Checked = false;
            to.Checked = false;
            filter.TextChanged+=delegate { FormStyle.Try(this,RefreshRows); };
            grid.SelectionChanged+=delegate { details.Enabled=edit.Enabled=remove.Enabled=Selected()!=null; };
            grid.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e) {
                if (e.RowIndex>=0) FormStyle.Try(this,ShowDetails);
            };
            RefreshRows();
        }

        private void RefreshRows()
        {
            var table=db.Trophies(profile);
            string term = filter.Text.Trim();
            var filtered = table.Clone();
            foreach (DataRow row in table.Rows)
            {
                var date = DateTime.ParseExact((string)row["SortDate"], DatabaseHelper.DateFormat, CultureInfo.InvariantCulture);
                if ((from.Checked && date < from.Value.Date) || (to.Checked && date > to.Value.Date)) continue;
                if (!DatabaseHelper.Matches(row["Животное"], term) && !DatabaseHelper.Matches(row["Место"], term)) continue;
                filtered.ImportRow(row);
            }
            var view = filtered.DefaultView;
            view.Sort = oldestFirst ? "SortDate ASC, Id ASC" : "SortDate DESC, Id DESC";
            grid.DataSource=view;
            foreach (var key in new[]{"Id","Оружие","Заметки","SortDate","AnimalId","WeaponId"})
                grid.Columns[key].Visible=false;
            grid.Columns["Дата"].SortMode=DataGridViewColumnSortMode.Programmatic;
            grid.Columns["Дата"].HeaderCell.SortGlyphDirection = oldestFirst ? SortOrder.Ascending : SortOrder.Descending;
            decimal weight=0;
            foreach (DataRowView row in view)
                if (row["Вес, кг"]!=DBNull.Value) weight+=Convert.ToDecimal(row["Вес, кг"]);
            totals.Text=string.Format("Записей: {0}    Общий вес: {1:0.##} кг",view.Count,weight);
            print.Enabled=excel.Enabled=pdf.Enabled=view.Count>0;
            details.Enabled=edit.Enabled=remove.Enabled=Selected()!=null;
        }

        private DataRowView Selected()
        {
            return grid.CurrentRow==null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
        }

        private void ShowDetails()
        {
            var row=Selected();
            if (row==null) return;
            using (var form=new Form())
            using (var picture=new PictureBox { Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.White })
            {
                FormStyle.Setup(form,"Детали трофея",660,610);
                var info=new TextBox{ReadOnly=true,Multiline=true,Dock=DockStyle.Top,Height=205,ScrollBars=ScrollBars.Vertical};
                foreach (var key in new[]{"Животное","Дата","Вес, кг","Место","Оружие","Заметки","Фото"})
                    info.AppendText(key+": "+(row[key]==DBNull.Value ? "—" : Convert.ToString(row[key]))+Environment.NewLine);
                string path=Convert.ToString(row["Фото"]);
                if (!string.IsNullOrWhiteSpace(path))
                {
                    try { using (var image=Image.FromFile(path)) picture.Image=new Bitmap(image); }
                    catch (Exception error) when (error is IOException || error is ArgumentException || error is UnauthorizedAccessException || error is OutOfMemoryException)
                    {
                        info.AppendText("Фотография недоступна.");
                    }
                }
                form.Controls.Add(picture);
                form.Controls.Add(info);
                try { form.ShowDialog(this); }
                finally { if (picture.Image!=null) picture.Image.Dispose(); }
            }
        }

        private void Delete()
        {
            var row=Selected();
            if (row==null) return;
            if (MessageBox.Show(this,"Удалить выбранную запись из журнала?","Подтверждение",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            db.DeleteTrophy(profile,Convert.ToInt64(row["Id"]));
            RefreshRows();
        }

        private void Edit()
        {
            var row = Selected();
            if (row == null) return;
            using (var form = new TrophyEntryForm(db, profile, row))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshRows();
        }

        private void ExportExcel()
        {
            using (var dialog = new SaveFileDialog { Filter="Книга Excel (*.xlsx)|*.xlsx", FileName="Журнал трофеев.xlsx" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var rows = new List<DataRowView>();
                foreach (DataGridViewRow row in grid.Rows) rows.Add((DataRowView)row.DataBoundItem);
                ExcelExport.Save(dialog.FileName, rows, totals.Text);
            }
        }

        private void Print(bool pdf)
        {
            var lines=new List<string>();
            foreach (DataGridViewRow gridRow in grid.Rows)
            {
                var row=(DataRowView)gridRow.DataBoundItem;
                string place=Convert.ToString(row["Место"]).Replace("\r"," ").Replace("\n"," ");
                lines.Add(string.Format("{0} · {1} · {2} · {3}",row["Дата"],row["Животное"],
                    row["Вес, кг"]==DBNull.Value ? "—" : row["Вес, кг"]+" кг",place));
            }
            if (!pdf)
            {
                PrintHelper.Journal(this,lines,totals.Text);
                return;
            }
            using (var dialog = new SaveFileDialog { Filter="PDF (*.pdf)|*.pdf", FileName="Журнал трофеев.pdf" })
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    PdfExport.Save(dialog.FileName, lines, totals.Text);
        }
    }

}
