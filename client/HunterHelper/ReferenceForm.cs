using System;
using System.Data;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class ReferenceForm : Form
    {
        private const string OfflineDocumentation = "Сведения в карточке · офлайн";

        private static readonly Dictionary<string, string> WeaponSourceNotes = new Dictionary<string, string>
        {
            { "МР-18М-М", "Масса указанного в каталоге исполнения — 2,8 кг. Источник: каталог Baikal 2023, с. 8." },
            { "МР-135", "Масса указанного в каталоге исполнения — 3,4 кг. Источник: каталог Baikal 2023, с. 14." },
            { "МР-155", "Каталог различает исполнения 12-го и 20-го калибров. Масса приведённых вариантов — 3,15 и 2,9 кг соответственно. Источник: каталог Baikal 2023, с. 20." },
            { "МР-156", "От МР-155 отличается инерционным принципом работы автоматики. Источник: статья «Возвращение. Инерционное ружьё МР-156», журнал «Калашников», 2017." },
            { "МР-27М (ИЖ-27)", "В каталоге есть исполнения 12-го и 16-го калибров. Масса указанного исполнения 12-го калибра — 3,6 кг. Источник: каталог Baikal 2023, с. 28." },
            { "МР-43 (ИЖ-43)", "В каталоге указаны исполнения 12-го, 16-го и 20-го калибров. Источник: каталог Baikal 2023, с. 35." },
            { "МР-94 «Тайга»", "В каталоге комбинированная модель МР-94 представлена в нескольких исполнениях нарезного ствола. Масса указанного образца — 3,8 кг. Источник: каталог Baikal 2023, с. 42." },
            { "Huglu Hawk", "В обзоре конкретного исполнения Hawk Silver указана модель 12-го калибра. Источник: обзор «Ружье Huglu Hawk Silver», 2023." },
            { "ТОЗ-34", "В кадастре базовая модель записана как двуствольная ТОЗ-34; ТОЗ-34-16 и ТОЗ-34-20 имеют отдельные записи. Источник: кадастр гражданского и служебного оружия." },
            { "CZ Mallard", "В каталоге CZ-USA для Mallard указаны два спусковых крючка. Источник: архивный каталог CZ-USA Shotguns, редакция 2011 года." },
            { "Stoeger M2000", "Кадастр перечисляет исполнения 2000 A Standard, Delux, Camo и Synthetic. Источник: кадастр гражданского и служебного оружия." },
            { "Armsan A612", "В каталоге серии A612 указано исполнение A 612 W с деревянной ложей. Источник: технический каталог Armsan." },
            { "Сайга-12К", "В кадастре обозначение относится к гладкоствольной модели 12-го калибра. Источник: карточка № 13240 кадастра гражданского и служебного оружия." },
            { "Сайга-20К", "Исполнение К внесено отдельно от базовой «Сайги-20». Источник: кадастр гражданского и служебного оружия." },
            { "Сайга-20С", "Обозначение 20С относится к отдельному исполнению серии «Сайга-20». Источник: опубликованный технический каталог «Сайга»." },
            { "Вепрь-12 Молот (ВПО-205)", "ВПО-205 — заводской индекс семейства. В сертификате перечислены отдельные исполнения. Источник: сертификат РОСС RU С-RU.АЯ09.В.00836/22." },
            { "Бекас-РП-12М", "Базовое обозначение по кадастру — «Бекас-12М», РП-12М.00.00. Источник: кадастр гражданского и служебного оружия." },
            { "Сайга-308-1", "В справочнике Росстата отдельно указано исполнение 61 модели «Сайга-308-1». Источник: справочник продукции Росстата, позиция 25.40.12.500.00021." },
            { "Сайга-МК (7,62×39)", "В техническом каталоге выделены исполнения МК 01 и 02; карточка относится к варианту 7,62×39. Источник: технический каталог «Сайга»." },
            { "Тигр", "В кадастре «Тигр-1» указан как отдельное исполнение Ижмаша. Источник: карточка № 13138 кадастра гражданского и служебного оружия." },
            { "Вепрь-308 (СОК-95)", "СОК-95 — обозначение базовой модели. В справочной литературе отдельно выделены производные СОК-95 М и СОК-95 МС. Источник: справочник Armoury Online, статья «Вепрь»." },
            { "Вепрь-Хантер", "ВПО-101 и ВПО-102 зарегистрированы как отдельные исполнения семейства. Источник: карточки № 13179 и № 13180 кадастра гражданского и служебного оружия." },
            { "ОП-СКС", "ОП-СКС — гражданское обозначение варианта самозарядного карабина Симонова. Источник: открытая справочная публикация о гражданских вариантах СКС." },
            { "Лось-145 (.308 Win)", "Ижевский механический завод использует в реестре обозначение «145 Лось». Источник: реестр российской промышленной продукции, запись 10759800." }

        };

        public ReferenceForm()
        {
            InitializeComponent();
        }

        internal ReferenceForm(DatabaseHelper db, bool animals) : this()
        {
            FormStyle.ApplyIcon(this);
            Text = animals ? "Справочник животных" : "Справочник оружия";
            modeLabel.Text = animals ? "Сезон 2026–2027" : "Документация производителя";
            district.Visible = seasonScope.Visible = animals;
            documentation.Visible = !animals;
            Action refresh = delegate
            {
                var rows = db.Reference(animals, filter.Text.Trim(), seasonScope.SelectedItem as string ?? DatabaseHelper.SeasonScope);
                if (animals)
                {
                    var selected = district.SelectedItem as DistrictCatalog;
                    rows.Columns.Add("Район", typeof(string));
                    for (int i = rows.Rows.Count - 1; i >= 0; i--)
                    {
                        var row = rows.Rows[i];
                        var name = (string)row["Животное"];
                        if (selected != null && !selected.HasContext(name))
                            rows.Rows.RemoveAt(i);
                        else
                        {
                            string names = selected == null ? DistrictCatalog.NamesFor(name) : selected.Name;
                            row["Район"] = names.Length == 0 ? "Нет районных данных" : names;
                        }
                    }
                }
                if (!animals)
                {
                    foreach (DataRow row in rows.Rows)
                    {
                        if (WeaponSourceNotes.ContainsKey(Convert.ToString(row["Название"]))
                            && Convert.ToString(row[DatabaseHelper.DocumentationColumn]) == "Документ производителя не найден")
                            row[DatabaseHelper.DocumentationColumn] = OfflineDocumentation;
                    }
                }
                grid.DataSource = rows;
                if (animals)
                {
                    grid.Columns["Начало сезона"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    grid.Columns["Окончание сезона"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
                else
                    grid.Columns[DatabaseHelper.DocumentationColumn].HeaderText = "Документация и источники";
            };
            find.Click += delegate { FormStyle.Try(this, refresh); };
            clear.Click += delegate
            {
                filter.Clear();
                if (animals) { district.SelectedIndex = 0; seasonScope.SelectedIndex = 0; }
                FormStyle.Try(this, refresh);
            };
            filter.KeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if (e.KeyCode==Keys.Enter)
                {
                    e.SuppressKeyPress=true;
                    FormStyle.Try(this,refresh);
                }
            };
            Action openDetails;
            if (animals)
            {
                district.Items.Add("Весь край");
                district.Items.AddRange(DistrictCatalog.All);
                district.SelectedIndex = 0;
                seasonScope.Items.AddRange(new object[] { DatabaseHelper.SeasonScope, DatabaseHelper.PublicScope, DatabaseHelper.RegionalScope });
                seasonScope.SelectedIndex = 0;
                seasonScope.SelectedIndexChanged += delegate { FormStyle.Try(this, refresh); };
                district.SelectedIndexChanged += delegate { FormStyle.Try(this, refresh); };
                openDetails = delegate
                {
                    var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
                    if (row == null) return;
                    string name = Convert.ToString(row["Животное"]);
                    var card = AnimalCard.Find(name);
                    if (card == null)
                    {
                        MessageBox.Show(this, "Для этой записи пока нет подробной карточки.", Text);
                        return;
                    }
                    card.Show(this, name, Convert.ToString(row["Категория"]), Convert.ToString(row["Регион"]), district.SelectedItem as DistrictCatalog, db.PublishedSeasons(name, seasonScope.SelectedItem as string ?? DatabaseHelper.SeasonScope), seasonScope.SelectedItem as string ?? DatabaseHelper.SeasonScope);
                };
            }
            else
            {
                openDetails = delegate
                {
                    var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
                    if (row != null) ShowWeaponDetails(row);
                };
                Action openDocumentation = delegate
                {
                    var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
                    if (row != null && Convert.ToString(row[DatabaseHelper.DocumentationColumn]) == OfflineDocumentation)
                    {
                        ShowWeaponDetails(row);
                        return;
                    }
                    Uri uri;
                    if (row == null || !Uri.TryCreate(Convert.ToString(row[DatabaseHelper.DocumentationColumn]),
                        UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
                    {
                        MessageBox.Show(this, "Для этой модели ссылка на документацию не указана.", Text);
                        return;
                    }

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri.AbsoluteUri)
                    {
                        UseShellExecute = true
                    });
                };
                documentation.Click += delegate { FormStyle.Try(this, openDocumentation); };
            }
            details.Click += delegate { FormStyle.Try(this, openDetails); };
            grid.SelectionChanged += delegate { details.Enabled = grid.CurrentRow != null; };
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0) FormStyle.Try(this, openDetails);
            };
            grid.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                FormStyle.Try(this, openDetails);
            };
            refresh();
            details.Enabled = grid.CurrentRow != null;
        }

        private void ShowWeaponDetails(DataRowView row)
        {
            string name = Convert.ToString(row["Название"]);
            string type = Convert.ToString(row["Тип"]);
            string caliber = Convert.ToString(row["Калибр"]);
            string description = Convert.ToString(row["Описание"]);
            string catalogNote = null;
            if (name == "Benelli Raffaello")
                catalogNote = "Raffaello — семейство Benelli. В каталоге Raffaello A.I. Silver представлена в двух калибрах: 12 и 20.";
            else if (name == "Benelli Argo")
                catalogNote = "В каталоге Benelli серия Argo E представлена, в частности, под названиями Prestige, Amazonia Green и Sequoia Brown.";
            if (catalogNote != null)
                description += Environment.NewLine + Environment.NewLine + catalogNote
                    + Environment.NewLine + "Источник: технический каталог Benelli.";
            string sourceNote;
            if (WeaponSourceNotes.TryGetValue(name, out sourceNote))
                description += Environment.NewLine + Environment.NewLine + sourceNote;
            if (caliber == "Не подтверждён" || string.IsNullOrWhiteSpace(caliber))
                caliber = "Для выбранной записи точный калибр не указан. Уточняется по исполнению.";
            if (string.IsNullOrWhiteSpace(description))
                description = type + ".";

            using (var window = new Form())
            {
                FormStyle.Setup(window, name, 760, 420);
                var content = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Text = string.Join(Environment.NewLine, name, "", "Тип", type,
                        "", "Калибр", caliber, "", "Описание", description)
                };
                var buttons = FormStyle.Bar();
                buttons.Dock = DockStyle.Bottom;
                var close = FormStyle.Button("Закрыть", delegate { window.Close(); });
                buttons.Controls.Add(close);
                window.CancelButton = close;
                window.Controls.Add(content);
                CatalogPhoto.Add(window,name,false);
                window.Controls.Add(buttons);
                window.ShowDialog(this);
            }
        }
    }
}
