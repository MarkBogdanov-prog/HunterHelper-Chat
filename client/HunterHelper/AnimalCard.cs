using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HunterHelper
{
    internal sealed class AnimalCard
    {
        private static readonly Lazy<Dictionary<string, AnimalCard>> Catalog =
            new Lazy<Dictionary<string, AnimalCard>>(Load);

        private readonly string scientificName;
        private readonly string appearance;
        private readonly string behavior;
        private readonly string tracks;
        private readonly string mass;
        private readonly string bookChapter;
        private readonly string bookNote;

        private AnimalCard(string[] fields)
        {
            scientificName = fields[1];
            appearance = fields[2];
            behavior = fields[3];
            tracks = fields[4];
            mass = fields[5];
            if (fields.Length == 8)
            {
                bookChapter = fields[6];
                bookNote = fields[7];
            }
        }

        internal static AnimalCard Find(string name)
        {
            AnimalCard card;
            return Catalog.Value.TryGetValue(name, out card) ? card : null;
        }

        private static Dictionary<string, AnimalCard> Load()
        {
            var cards = new Dictionary<string, AnimalCard>(StringComparer.OrdinalIgnoreCase);
            using (var stream = typeof(AnimalCard).Assembly.GetManifestResourceStream("HunterHelper.AnimalCards.tsv"))
            {
                if (stream == null) throw new InvalidOperationException("Файл карточек животных отсутствует в сборке.");
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var fields = line.Split('|');
                        if (fields.Length != 6 && fields.Length != 8)
                            throw new InvalidDataException("В справочнике обнаружена повреждённая карточка.");
                        cards.Add(fields[0], new AnimalCard(fields));
                    }
                }
            }
            return cards;
        }

        internal void Show(IWin32Window owner, string name, string category, string region, DistrictCatalog district, System.Data.DataTable periods, string seasonScope)
        {
            using (var window = new Form())
            {
                FormStyle.Setup(window, name, 760, 555);
                bool publicGrounds = seasonScope == DatabaseHelper.PublicScope;
                bool regional = seasonScope == DatabaseHelper.RegionalScope;
                var body = new StringBuilder();
                body.AppendLine(name);
                body.AppendLine("Научное обозначение: " + scientificName);
                body.AppendLine(category + " · " + region);
                Append(body, "Внешний вид", appearance);
                if (name == "Пятнистый олень")
                    body.AppendLine("Источник о размерах: https://animaldiversity.org/accounts/Cervus_nippon/");
                Append(body, "Масса взрослых", mass);
                string massSource = null;
                switch (name)
                {
                    case "Заяц-русак": massSource = "https://animaldiversity.org/accounts/Lepus_europaeus/"; break;
                    case "Лысуха": massSource = "https://web-cdn.rspb.org.uk/birds-and-wildlife/eurasian-coot"; break;
                    case "Камышница": massSource = "https://www.rspb.org.uk/birds-and-wildlife/moorhen"; break;
                    case "Улиты":
                        massSource = "https://www.rspb.org.uk/birds-and-wildlife/wood-sandpiper/ и https://www.rspb.org.uk/birds-and-wildlife/greenshank/";
                        break;
                    case "Кабан": massSource = "https://animaldiversity.org/accounts/Sus_scrofa/"; break;
                    case "Косуля европейская": massSource = "https://animaldiversity.org/accounts/Capreolus_capreolus/"; break;
                    case "Кавказский благородный олень":
                    case "Европейский благородный олень": massSource = "https://catalogimages.wiley.com/images/db/pdf/9781394221349.excerpt.pdf"; break;
                    case "Тур кавказский": massSource = "https://www.conservationleadershipprogramme.org/wp-content/uploads/2024/12/Conservation-of-west-Caucasian-Tur_2006_Final-Report.pdf"; break;
                    case "Бекасы": massSource = "https://science.rspca.org.uk/documents/d/science/bird-weight-chart-s-y"; break;
                    case "Турухтан": massSource = "https://www.rspb.org.uk/birds-and-wildlife/ruff/"; break;
                    case "Вальдшнеп": massSource = "https://www.rspb.org.uk/birds-and-wildlife/woodcock"; break;
                }
                if (massSource != null) body.AppendLine("Источник о массе: " + massSource);
                Append(body, "Среда обитания и повадки", behavior);
                Append(body, "Следы", tracks);
                if (name == "Сурок")
                    Append(body, "Сведения по Краснодарскому краю",
                        "Степной сурок упомянут в краевой схеме 2014 года. В проверенных источниках не удалось подтвердить современное присутствие в конкретном районе. Источник: https://base.garant.ru/36994892/53f89421bbdaf741eb2d1ecc4ddb4c33/");
                if (name == "Бурый медведь" || name == "Тур кавказский" || name == "Куница каменная"
                    || name == "Кавказский благородный олень" || name == "Куница лесная")
                    Append(body, "Данные Кавказского заповедника",
                        "Вид отмечен в обзоре фауны заповедника. Источник о природоохранной территории: https://www.kavkazzapoved.ru/zhivotnyy-mir-zapovednika");

                if (bookNote != null)
                {
                    Append(body, "По книге «Легенды охоты»", bookNote);
                    body.AppendLine("Источник: В. Н. Сингаевский, «Легенды охоты», 2012, " + bookChapter + ".");
                    body.AppendLine("Электронная копия: https://ru.djvu.online/file/uuAzJ7S0sLtuz");
                }
                Append(body, "Федеральные ограничения по оружию и боеприпасам", WeaponRestrictions(name, category));
                Append(body, "Сезон и разрешение",
                    "Сверяй сезон, ограничения Краснодарского края и условия разрешения для конкретного вида и угодья.");
                if (periods.Rows.Count == 0)
                {
                    string reason = "Для выбранной территории подходящий период пока не внесён.";
                    switch (name)
                    {
                        case "Хрустан":
                            reason = "ККОООР указывает хрустана в перечне краснокнижных видов. Для этой карточки срок не указан.";
                            break;
                        case "Веретенники":
                        case "Кроншнепы":
                            reason = "Группа включает охраняемые виды. Единого периода для всей группы нет в справочнике.";
                            break;
                        case "Пятнистый олень":
                        case "Тур кавказский":
                            reason = "Для выбранной территории дат нет. Справочные даты доступны в режиме «Краснодарский край · общий календарь». Наличие квоты и условия уточняй по документам для конкретного угодья.";
                            break;
                    }
                    Append(body, "Периоды сезона 2026–2027", reason);
                }
                else
                {
                    Append(body, "Периоды сезона 2026–2027", publicGrounds
                        ? "Краевые периоды для справки по общедоступным угодьям. Проверь режим и разрешение для конкретного участка."
                        : regional
                            ? "Общие сроки по краю. Это справочные даты; применимость к угодью и наличие разрешения проверяются отдельно."
                            : "По положению для хозяйств ККОООР. Выбор района не меняет область действия источника.");
                    foreach (System.Data.DataRow period in periods.Rows)
                        body.AppendLine(period[0] + " – " + period[1] + ". " + period[3]);
                }
                if (district != null)
                {
                    Append(body, "Места обитания · " + district.Name, district.Landscape);
                    body.AppendLine("Источник о районе: " + district.LandscapeSource);
                    if (name == "Кабан" && district.Name == "Крымский район")
                        body.AppendLine("Предгорные леса и долины района сходны с типичной средой кабана. Наблюдение у села Русского и точное угодье для этой местности не подтверждены.");
                    if ((name == "Кабан" || name == "Косуля европейская") && district.Name == "Северский район")
                        body.AppendLine("Хозяйство указывает этот вид среди местной фауны: https://www.vookg.ru/pages/vafip_oh.php");
                    body.AppendLine("Ландшафт и сведения о фауне района не подтверждают наличие выбранного животного в конкретной точке.");
                    Append(body, "Охотничьи угодья района", district.Grounds);
                    body.AppendLine("Источник об угодьях: " + district.GroundsSource);
                    body.AppendLine("Границы и режим территории проверяй по схеме края № 464. Для общедоступных угодий действуют порядок выдачи разрешений и ограничения по месту, виду и срокам.");
                }
                else
                {
                    string districts = DistrictCatalog.NamesFor(name);
                    if (districts.Length > 0)
                        Append(body, "Районы со справочными сведениями", districts + ". Выбери район в списке, чтобы увидеть сведения об угодьях и источники.");
                    else
                        Append(body, "Сведения по районам", "Для этой записи пока нет районного источника. В справочнике доступно общее описание среды обитания.");
                }
                var text = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Text = body.ToString()
                };
                var buttons = FormStyle.Bar();
                buttons.Dock = DockStyle.Bottom;
                var close = FormStyle.Button("Закрыть", delegate { window.Close(); });
                buttons.Controls.Add(close);
                if (periods.Rows.Count > 0)
                    AddSourceButton(buttons, window, "Источник дат", Convert.ToString(periods.Rows[0][4]));
                if (regional)
                    AddSourceButton(buttons, window, "Лимиты и квоты края", DatabaseHelper.QuotaSource);
                if (publicGrounds)
                {
                    AddSourceButton(buttons, window, "Документы ОДОУ", DatabaseHelper.PublicPermitSource);
                    AddSourceButton(buttons, window, "Зоны охраны", DatabaseHelper.RegionalRestrictionsSource);
                }
                AddSourceButton(buttons, window, "Правила охоты РФ", "https://www.consultant.ru/document/cons_doc_LAW_361066/2538e3f0a6d3b095929c74fc678c73de9b78eabb/");
                if (district != null)
                {
                    AddSourceButton(buttons, window, "Схема края", DistrictCatalog.RegionalScheme);
                    AddSourceButton(buttons, window, "Источник об угодьях", district.GroundsSource);
                    if (!publicGrounds)
                        AddSourceButton(buttons, window, "Порядок выдачи разрешений", DistrictCatalog.PermitOrder);
                }
                window.CancelButton = close;
                window.Controls.Add(text);
                CatalogPhoto.Add(window,name,true);
                window.Controls.Add(buttons);
                text.Select(0, 0);
                window.ShowDialog(owner);
            }
        }

        private static string WeaponRestrictions(string name, string category)
        {
            if (category.EndsWith("дичь", StringComparison.Ordinal))
                return "П. 62.19. При любительской и спортивной охоте на пернатую дичь запрещено использовать нарезное длинноствольное оружие и нарезные стволы комбинированного оружия. Исключения перечислены в самом пункте. "
                    + "П. 62.21. Для гладкоствольного оружия запрещены пули, а также дробь и картечь крупнее 5 мм. Здесь 5 мм — диаметр дробины или картечины.";

            switch (name)
            {
                case "Заяц-русак":
                case "Белка":
                case "Енот-полоскун":
                case "Куница лесная":
                case "Куница каменная":
                case "Хорь лесной":
                case "Хорь степной":
                case "Ондатра":
                    return "П. 62.20. При любительской и спортивной охоте на этот вид запрещены нарезное длинноствольное оружие и нарезные стволы комбинированного оружия калибром более 5,7 мм.";
                case "Барсук":
                    return "П. 62.20. При любительской и спортивной охоте на барсука запрещены нарезное длинноствольное оружие и нарезные стволы комбинированного оружия калибром более 8 мм.";
            }

            if (name == "Кабан" || name == "Косуля европейская")
                return "П. 62.5. Для копытных действует запрет на дробь и картечь с отдельными исключениями для этого вида. Условия исключения указаны в тексте пункта.";

            if (category == "Дикие копытные животные" || name == "Бурый медведь")
                return "П. 62.5. Для этого вида запрещено использовать патроны с дробью или картечью.";

            return "П. 62.20 не устанавливает отдельного предела калибра для этого вида. Общие запреты и условия охоты смотри в Правилах охоты и региональных документах.";
        }

        private static void AddSourceButton(FlowLayoutPanel panel, Form owner, string title, string url)
        {
            panel.Controls.Add(FormStyle.Button(title, delegate {
                FormStyle.Try(owner, delegate {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                });
            }));
        }

        private static void Append(StringBuilder body, string heading, string value)
        {
            body.AppendLine();
            body.AppendLine(heading);
            body.AppendLine(value);
        }
    }
}
