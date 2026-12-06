using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace HunterHelper
{
    internal sealed class DatabaseHelper
    {
        internal const string DateFormat = "yyyy-MM-dd";
        internal const string DisplayDate = "dd.MM.yyyy";
        private readonly string connectionString;

        internal DatabaseHelper(string path)
        {
            connectionString = new SQLiteConnectionStringBuilder { DataSource = path, Version = 3 }.ToString();
            using (var db = Open())
            using (var transaction = db.BeginTransaction())
            {
                int version = Convert.ToInt32(Scalar(db, "PRAGMA user_version"));
                if (version == 0)
                {
                    bool legacy = Convert.ToInt32(Scalar(db,
                        "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Trophies'")) != 0;
                    if (legacy)
                        RenameLegacyTables(db);

                    Execute(db, Schema);
                    if (legacy)
                        ImportLegacy(db);
                    else
                        Seed(db);

                    
                }
                else if (version > 11)
                {
                    throw new InvalidOperationException("Эта версия программы не поддерживает формат базы данных.");
                }
                if (version < 2)
                {
                    UpdateAnimalCatalog(db);
                }
                if (version < 3)
                {
                    Execute(db, "ALTER TABLE Seasons ADD COLUMN SourceUrl TEXT; ALTER TABLE Seasons ADD COLUMN Conditions TEXT;");
                    SeedPublishedSeasons(db);
                    Execute(db, "PRAGMA user_version = 3");
                }
                if (version < 4)
                {
                    SeedAdditionalSeasons(db);
                    Execute(db, "PRAGMA user_version = 4");
                }
                if (version < 5)
                {
                    Execute(db, @"ALTER TABLE Animals ADD COLUMN VisibleInHuntingCatalog INTEGER NOT NULL DEFAULT 1
 CHECK(VisibleInHuntingCatalog IN (0,1));
 UPDATE Animals SET VisibleInHuntingCatalog=0 WHERE Name IN ('Хрустан','Кроншнепы','Веретенники');
 PRAGMA user_version = 5;");
                }
                if (version < 6)
                {
                    SeedRegionalReference(db);
                    Execute(db, "PRAGMA user_version = 6");
                }
                if (version < 7)
                {
                    Execute(db, "ALTER TABLE Weapons RENAME COLUMN StoreUrl TO DocumentationUrl;");
                    SeedWeaponReference(db);
                    Execute(db, "PRAGMA user_version = 7");
                }
                if (version < 8)
                {
                    CompleteWeaponDocumentation(db);
                    Execute(db, "PRAGMA user_version = 8");
                }
                if (version < 9)
                {
                    CompleteWeaponSpecifications(db);
                    Execute(db, "PRAGMA user_version = 9");
                }
                if (version < 10)
                {
                    Execute(db, @"UPDATE Weapons SET DocumentationUrl=@p0
 WHERE Name='Armsan A612' AND (DocumentationUrl IS NULL OR trim(DocumentationUrl)='')",
                        "https://armsan.com/content/files/other-files/C11F0D89-0EDB-43BA-99B7-5682743E77D1.pdf");
                    Execute(db, @"UPDATE Weapons SET Caliber='Silver: 12'
 WHERE Name='Huglu Hawk' AND (Caliber IS NULL OR trim(Caliber)='')");
                    Execute(db, "PRAGMA user_version = 10");
                }
                if (version < 11)
                {
                    Execute(db, @"CREATE TABLE LocalAccount(
 Id INTEGER PRIMARY KEY CHECK(Id=1),
 Login TEXT NOT NULL,
 Salt BLOB NOT NULL CHECK(length(Salt)=16),
 PasswordHash BLOB NOT NULL CHECK(length(PasswordHash)=32)
); PRAGMA user_version = 11;");
                }
                transaction.Commit();
            }
        }

        internal DataRow LocalAccount()
        {
            var rows = Query("SELECT Login, Salt, PasswordHash FROM LocalAccount WHERE Id=1");
            return rows.Rows.Count == 0 ? null : rows.Rows[0];
        }

        internal bool RegisterAccount(string login, byte[] salt, byte[] hash)
        {
            using (var db = Open())
                return Execute(db, @"INSERT OR IGNORE INTO LocalAccount (Id,Login,Salt,PasswordHash)
 VALUES (1,@p0,@p1,@p2)", login, salt, hash) == 1;
        }

        internal bool ChangeAccountPassword(byte[] previousHash, byte[] salt, byte[] hash)
        {
            using (var db = Open())
                return Execute(db, "UPDATE LocalAccount SET Salt=@p0, PasswordHash=@p1 WHERE Id=1 AND PasswordHash=@p2",
                    salt, hash, previousHash) == 1;
        }

        private SQLiteConnection Open()
        {
            var db = new SQLiteConnection(connectionString);
            try
            {
                db.Open();
                Execute(db, "PRAGMA foreign_keys=ON; PRAGMA busy_timeout=5000;");
                return db;
            }
            catch
            {
                db.Dispose();
                throw;
            }
        }

        private const string Schema = @"
CREATE TABLE Profile(
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 FullName TEXT NOT NULL CHECK(length(trim(FullName)) BETWEEN 1 AND 100),
 LicenseNumber TEXT NOT NULL UNIQUE CHECK(length(trim(LicenseNumber)) BETWEEN 1 AND 20),
 IssueDate TEXT NOT NULL CHECK(length(IssueDate)=10 AND date(IssueDate,'+0 days') IS IssueDate),
 Experience INTEGER NOT NULL DEFAULT 0 CHECK(typeof(Experience)='integer' AND Experience>=0)
);
CREATE TABLE Animals(
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 Name TEXT NOT NULL UNIQUE CHECK(length(trim(Name)) BETWEEN 1 AND 60),
 Category TEXT NOT NULL CHECK(length(trim(Category)) BETWEEN 1 AND 40),
 Description TEXT CHECK(length(Description)<=255)
);
CREATE TABLE Weapons(
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 Name TEXT NOT NULL CHECK(length(trim(Name)) BETWEEN 1 AND 80),
 Type TEXT NOT NULL CHECK(length(trim(Type)) BETWEEN 1 AND 40),
 Caliber TEXT CHECK(length(Caliber)<=20),
 Description TEXT CHECK(length(Description)<=255),
 StoreUrl TEXT
);
CREATE TABLE Seasons(
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 AnimalId INTEGER NOT NULL REFERENCES Animals(Id) ON DELETE RESTRICT,
 StartDate TEXT NOT NULL CHECK(length(StartDate)=10 AND date(StartDate,'+0 days') IS StartDate),
 EndDate TEXT NOT NULL CHECK(length(EndDate)=10 AND date(EndDate,'+0 days') IS EndDate AND EndDate>=StartDate),
 Region TEXT NOT NULL DEFAULT 'Краснодарский край' CHECK(length(trim(Region)) BETWEEN 1 AND 100)
);
CREATE TABLE Trophies(
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 ProfileId INTEGER NOT NULL REFERENCES Profile(Id) ON DELETE CASCADE,
 AnimalId INTEGER NOT NULL REFERENCES Animals(Id) ON DELETE RESTRICT,
 WeaponId INTEGER REFERENCES Weapons(Id) ON DELETE SET NULL,
 HarvestDate TEXT NOT NULL CHECK(length(HarvestDate)=10 AND date(HarvestDate,'+0 days') IS HarvestDate),
 Weight REAL CHECK(typeof(Weight) IN ('integer','real') AND Weight>0 OR Weight IS NULL),
 Location TEXT NOT NULL CHECK(length(trim(Location)) BETWEEN 1 AND 255),
 PhotoPath TEXT CHECK(length(PhotoPath)<=255),
 Notes TEXT CHECK(length(Notes)<=255)
);
CREATE INDEX IX_Seasons_Animal ON Seasons(AnimalId, Region, StartDate, EndDate);
CREATE INDEX IX_Trophies_Profile_Date ON Trophies(ProfileId, HarvestDate, Id);
CREATE INDEX IX_Trophies_Animal ON Trophies(AnimalId);
CREATE INDEX IX_Trophies_Weapon ON Trophies(WeaponId);";

        private static void Seed(SQLiteConnection db)
        {
            Execute(db, @"
INSERT INTO Weapons(Name,Type,Caliber,Description) VALUES
 ('Образец А','Гладкоствольное','12','Учебная запись'),
 ('Образец Б','Нарезное',NULL,'Учебная запись');");
        }

        internal const string DocumentationColumn = "Ссылка на документацию производителя";

        private static void SeedWeaponReference(SQLiteConnection db)
        {
            const string breakAction = "Гладкоствольное переломное";
            const string semiauto = "Гладкоствольное самозарядное";
            const string pump = "Гладкоствольное помповое";
            const string rifle = "Нарезное самозарядное";
            const string bolt = "Нарезное с продольно-скользящим затвором";
            const string vertical = "Два гладких ствола расположены вертикально.";
            const string horizontal = "Два гладких ствола расположены горизонтально.";
            const string inertia = "Модель с инерционным принципом перезаряжания.";
            const string gas = "Модель с газоотводной системой перезаряжания.";
            const string variants = "Характеристики зависят от исполнения.";
            var entries = new[]
            {
                new[] { "МР-27М (ИЖ-27)", breakAction, null, vertical, null },
                new[] { "ТОЗ-34", breakAction, null, vertical, null },
                new[] { "МР-43 (ИЖ-43)", breakAction, null, horizontal, null },
                new[] { "МР-18М-М", breakAction, null, "Одноствольная модель. Ствол открывается на шарнире.", null },
                new[] { "ATA Arms SP", breakAction, null, vertical + " " + variants, null },
                new[] { "CZ Mallard", breakAction, null, vertical, null },
                new[] { "Huglu Hawk", breakAction, null, vertical, null },
                new[] { "МР-155", semiauto, null, gas, null },
                new[] { "МР-156", semiauto, null, inertia, null },
                new[] { "ATA Arms Neo 12", semiauto, "12", inertia, null },
                new[] { "Stoeger M2000", semiauto, "12", inertia, null },
                new[] { "Stoeger M3000", semiauto, "12", inertia, "https://stoegerindustries.com/sites/default/files/content/media/manuals/2021-12/m3000_owners_manual.pdf" },
                new[] { "Huglu Renova", semiauto, null, inertia, null },
                new[] { "Armsan A612", semiauto, "12", gas, null },
                new[] { "Hatsan Escort", semiauto, null, "Семейство. Запись относится к самозарядным исполнениям; параметры зависят от версии.", null },
                new[] { "Beretta A400", semiauto, "12 или 20", "Семейство газоотводных моделей. Калибр зависит от исполнения.", "https://dam.beretta.com/content/dam/beretta/manuals/shotgun/semiauto/2026/EN%20SEMIAUTO%20FEB%202026%20A4.cleaned.pdf" },
                new[] { "Benelli M2", semiauto, null, inertia + " " + variants, "https://benelli.it/en/brochures?fam=M2" },
                new[] { "Benelli Raffaello", semiauto, null, inertia + " " + variants, null },
                new[] { "Сайга-12К", semiauto, "12", "Семейство гладкоствольных моделей с коробчатым магазином.", null },
                new[] { "Сайга-20К", semiauto, "20", "Исполнение семейства Сайга-20 с коробчатым магазином.", null },
                new[] { "Сайга-20С", semiauto, "20", "Исполнение семейства Сайга-20 с коробчатым магазином.", null },
                new[] { "Вепрь-12 Молот (ВПО-205)", semiauto, "12", "Гладкоствольная модель с коробчатым магазином.", null },
                new[] { "МР-135", pump, "12", "Модель с ручным перезаряжанием движением цевья.", null },
                new[] { "Бекас-РП-12М", pump, "12", "Модель с ручным перезаряжанием движением цевья.", null },
                new[] { "Hatsan Escort Aimguard", pump, null, "Помповая модель семейства Escort.", null },
                new[] { "Fabarm SDASS", pump, null, "Семейство моделей с ручным перезаряжанием движением цевья.", null },
                new[] { "Сайга-308-1", rifle, ".308 Win", "Самозарядный карабин. " + variants, null },
                new[] { "Сайга-МК (7,62×39)", rifle, "7,62×39", "Нарезное исполнение семейства Сайга-МК.", null },
                new[] { "Тигр", rifle, null, "Семейство самозарядных карабинов. Калибр зависит от исполнения.", null },
                new[] { "Вепрь-308 (СОК-95)", rifle, ".308 Win", "Модель нарезного семейства Вепрь.", null },
                new[] { "Вепрь-Хантер", rifle, null, "Семейство самозарядных карабинов. " + variants, null },
                new[] { "ОП-СКС", rifle, "7,62×39", "Гражданская модель на базе самозарядного карабина СКС.", null },
                new[] { "Browning BAR", rifle, null, "Семейство самозарядных винтовок. " + variants, "https://www.browning.com/support/owners-manuals/bar-rifle.html" },
                new[] { "Benelli Argo", rifle, null, gas + " " + variants, null },
                new[] { "Лось-145 (.308 Win)", bolt, ".308 Win", "Нарезной карабин с ручным перезаряжанием.", null },
                new[] { "ATA Arms Turqua (.308 Win)", bolt, ".308 Win", "Исполнение винтовки Turqua с ручным перезаряжанием.", null },
                new[] { "Franchi Horizon", bolt, null, "Семейство винтовок с ручным перезаряжанием. " + variants, "https://www.franchiusa.com/resources/manuals" },
                new[] { "CZ 557", bolt, null, "Семейство винтовок с ручным перезаряжанием. " + variants, "https://katalogy.czub.cz/cz-katalog-2021-en/106-107/" },
                new[] { "Sabatti Rover", bolt, null, "Семейство винтовок с ручным перезаряжанием. " + variants, null },
                new[] { "МР-94 «Тайга»", "Комбинированное переломное", null, "Вертикальный блок из гладкого и нарезного стволов. Калибры зависят от исполнения.", null }
            };
            foreach (var entry in entries)
                Execute(db, @"INSERT INTO Weapons(Name,Type,Caliber,Description,DocumentationUrl)
 SELECT @p0,@p1,@p2,@p3,@p4 WHERE NOT EXISTS(SELECT 1 FROM Weapons WHERE Name=@p0)", entry[0], entry[1], entry[2], entry[3], entry[4]);
        }

        private static void CompleteWeaponDocumentation(SQLiteConnection db)
        {
            const string ata = "https://www.ataarms.com/en/destek/";
            const string hatsan = "https://hatsan.com.tr/manuals/";
            const string huglu = "https://www.huglu.com.tr/upload/files/huglu-2025-tr-katalog.pdf";
            var sources = new[]
            {
                new[] { "ATA Arms SP", ata },
                new[] { "ATA Arms Neo 12", ata },
                new[] { "ATA Arms Turqua (.308 Win)", ata },
                new[] { "Hatsan Escort", hatsan },
                new[] { "Hatsan Escort Aimguard", hatsan },
                new[] { "Huglu Renova", huglu },
                new[] { "Huglu Hawk", huglu },
                new[] { "Fabarm SDASS", "https://www.fabarm.com/web_eng/manuali.asp" },
                new[] { "Sabatti Rover", "https://www.sabatti.it/storage/app/media/download/Sabatti%20ROVER%20rifles%202022%20ENG.pdf" }
            };
            foreach (var source in sources)
                Execute(db, @"UPDATE Weapons SET DocumentationUrl=@p1
 WHERE Name=@p0 AND (DocumentationUrl IS NULL OR trim(DocumentationUrl)='')", source[0], source[1]);
        }

        private static void CompleteWeaponSpecifications(SQLiteConnection db)
        {
            // Entries for families list verified examples; the exact caliber depends on the variant.
            var calibers = new[]
            {
                // ATA, Benelli, Hatsan, Franchi, CZ and Sabatti technical catalogs.
                new[] { "ATA Arms SP", "12, 20" },
                new[] { "CZ Mallard", "напр. 12" },
                new[] { "Hatsan Escort", "PS: 12, 20" },
                new[] { "Browning BAR", "напр. .308 Win" },
                new[] { "Benelli M2", "12, 20" },
                new[] { "Benelli Raffaello", "12, 20, 28" },
                new[] { "Benelli Argo", "напр. .308 Win" },
                new[] { "Hatsan Escort Aimguard", "12, 20" },
                new[] { "Fabarm SDASS", "напр. 12" },
                new[] { "Franchi Horizon", "напр. .308 Win" },
                new[] { "CZ 557", "напр. .308 Win" },
                new[] { "Sabatti Rover", "напр. .308 Win" },
                new[] { "Huglu Renova", "12, 20" },
                // State registry and published model specifications.
                new[] { "ТОЗ-34", "12" },
                new[] { "МР-27М (ИЖ-27)", "напр. 12" },
                new[] { "МР-43 (ИЖ-43)", "напр. 12" },
                new[] { "МР-18М-М", "12, 16, 20, .410" },
                new[] { "МР-155", "напр. 12" },
                new[] { "МР-156", "12" },
                new[] { "Тигр", "напр. 7,62×54R" },
                new[] { "Вепрь-Хантер", "напр. .308 Win" },
                new[] { "МР-94 «Тайга»", "12 + нарезной" }
            };
            foreach (var entry in calibers)
                Execute(db, @"UPDATE Weapons SET Caliber=@p1
 WHERE Name=@p0 AND (Caliber IS NULL OR trim(Caliber)='')", entry[0], entry[1]);
            const string benelli = "https://benelli.it/uploads/aad760f0362268ec519f770e4ea5f232.pdf";
            var benelliModels = new[] { "Benelli Argo", "Benelli Raffaello" };
            foreach (var model in benelliModels)
                Execute(db, @"UPDATE Weapons SET DocumentationUrl=@p1
 WHERE Name=@p0 AND (DocumentationUrl IS NULL OR trim(DocumentationUrl)='')", model, benelli);

        }

        internal const string PublicScope = "ОДОУ · краевые периоды";
        internal const string PublicPermitSource = "https://base.garant.ru/414836843/";
        internal const string RegionalDatesSource = "https://www.oir.su/2021-01-13-krasnodarskiy-kray-sroki-ohoty-2021";
        internal const string RegionalRestrictionsSource = "https://krasnodarpravo.ru/postanovlenie/2024/05/30/n-329/";
        internal const string RegionalScope = "Краснодарский край · общий календарь";
        internal const string QuotaSource = "https://krasnodarpravo.ru/postanovlenie/2026/07/31/n-493/";
        internal const string SeasonScope = "Краснодарский край · хозяйства ККОООР";
        private const string SmallGameSource = "https://kkooor23.ru/положение-об-охоте-в-охотничьих-угодь-5/";
        private const string LargeGameSource = "https://kkooor23.ru/по-организации-и-оплате-охоты-на-копыт/";

        private static void SeedPublishedSeasons(SQLiteConnection db)
        {
            var periods = new[]
            {
                new[] { "Гуси|Утки|Лысуха", "2026-09-26", "2027-01-20", SmallGameSource, "Только виды из разрешения. Охраняемые виды исключены." },
                new[] { "Камышница", "2026-09-26", "2027-01-20", SmallGameSource, "Отдельный бланк разрешения." },
                new[] { "Пастушок|Обыкновенный погоныш", "2026-09-01", "2026-12-31", SmallGameSource, "Отдельный бланк разрешения. Проверь точный вид в разрешении." },
                new[] { "Перепел|Голуби|Горлицы|Вальдшнеп", "2026-08-15", "2026-12-31", SmallGameSource, "Из горлиц указана только кольчатая. Охраняемые виды исключены." },
                new[] { "Перепел|Голуби|Горлицы|Вальдшнеп", "2027-01-01", "2027-01-16", SmallGameSource, "Специальные условия продлённого периода, см. источник. Из горлиц указана кольчатая." },
                new[] { "Коростель", "2026-08-15", "2026-12-31", SmallGameSource, "Сверь наличие разрешения для конкретного хозяйства." },
                new[] { "Фазан", "2026-08-15", "2026-10-09", SmallGameSource, "Только самцы, в сопровождении штатного сотрудника хозяйства." },
                new[] { "Фазан", "2026-10-10", "2026-12-31", SmallGameSource, "Только самцы." },
                new[] { "Фазан", "2027-01-01", "2027-01-16", SmallGameSource, "Только самцы. Дополнительные условия см. в источнике." },
                new[] { "Заяц-русак|Лисица|Енотовидная собака", "2026-09-15", "2026-10-31", SmallGameSource, "Условия раннего периода см. в положении ККОООР." },
                new[] { "Заяц-русак|Лисица|Енотовидная собака|Волк|Шакал", "2026-11-01", "2027-01-20", SmallGameSource, "Сверь условия выбранного хозяйства." },
                new[] { "Заяц-русак|Лисица|Енотовидная собака", "2027-01-21", "2027-02-28", SmallGameSource, "Условия позднего периода см. в положении ККОООР." },
                new[] { "Волк|Шакал", "2026-08-01", "2026-10-31", SmallGameSource, "По решению районной или городской организации ККОООР." },
                new[] { "Волк|Шакал", "2027-01-21", "2027-03-31", SmallGameSource, "По решению районной или городской организации ККОООР." },
                new[] { "Енот-полоскун|Куница лесная|Куница каменная|Белка|Хорь лесной|Хорь степной|Ласка", "2026-10-15", "2027-02-11", SmallGameSource, "Под контролем хозяйства. Для групп и отдельных видов действуют специальные условия, см. источник." },
                new[] { "Сурок", "2026-06-15", "2026-09-30", SmallGameSource, "Отдельный бланк разрешения." },
                new[] { "Барсук", "2026-08-15", "2026-10-31", SmallGameSource, "Под контролем охотхозяйства." },
                new[] { "Ондатра|Водяная полёвка", "2026-11-01", "2027-02-28", SmallGameSource, "Специальные условия для каждого вида, см. источник." },
                new[] { "Кабан", "2026-11-01", "2026-12-31", LargeGameSource, "Основной период по положению ККОООР, кроме самок-вожачек. Дополнительные периоды и ограничения см. в источнике." },
                new[] { "Косуля европейская", "2026-11-01", "2027-01-10", LargeGameSource, "Основной период, все половозрастные группы. Для взрослых самцов есть отдельные периоды." },
                new[] { "Косуля европейская", "2026-08-01", "2026-08-15", LargeGameSource, "Только взрослые самцы, раздел 5 положения ККОООР." },
                new[] { "Косуля европейская", "2027-05-20", "2027-06-20", LargeGameSource, "Только взрослые самцы, раздел 5 положения ККОООР." },
                new[] { "Косуля европейская", "2027-07-15", "2027-07-31", LargeGameSource, "Только взрослые самцы, раздел 5 положения ККОООР." },
                new[] { "Кавказский благородный олень|Европейский благородный олень", "2026-11-01", "2027-01-10", LargeGameSource, "В документе указан благородный олень. Наличие квоты для конкретной формы проверь в угодье." },
                new[] { "Бурый медведь", "2026-10-01", "2026-12-31", LargeGameSource, "Сверь квоту и ограничения по полу и возрасту." },
                new[] { "Бурый медведь", "2027-03-21", "2027-05-30", LargeGameSource, "Сверь квоту и ограничения по полу и возрасту." },
            };
            foreach (var period in periods)
                foreach (string name in period[0].Split('|'))
                    Execute(db, @"INSERT INTO Seasons(AnimalId,StartDate,EndDate,Region,SourceUrl,Conditions)
 SELECT Id,@p1,@p2,@p3,@p4,@p5 FROM Animals WHERE Name=@p0", name, period[1], period[2], SeasonScope, period[3], period[4]);
        }

        private static void SeedAdditionalSeasons(SQLiteConnection db)
        {
            const string waders = "Бекасы|Гаршнеп|Дупели|Камнешарка|Мородунка|Травник|Тулес|Турухтан|Улиты|Чибис";
            InsertPeriods(db, waders, "2026-09-01", "2026-12-31", SeasonScope, SmallGameSource,
                "Кулики из перечня в п. 1.1. Охраняемые виды исключены; см. условия положения.");

            const string publicNote = "Краевой период для справки. Для конкретного ОДОУ проверь перечень разрешённых видов, границы, зоны охраны и условия разрешения.";
            InsertPeriods(db, waders + "|Пастушок|Обыкновенный погоныш", "2026-09-01", "2026-12-31", PublicScope,
                RegionalDatesSource, publicNote);
            InsertPeriods(db, "Гуси|Утки|Лысуха|Камышница", "2026-09-26", "2027-01-20", PublicScope,
                RegionalDatesSource, publicNote + " Охраняемые виды исключены.");
            InsertPeriods(db, "Перепел|Голуби|Горлицы|Вальдшнеп|Коростель", "2026-08-15", "2026-12-31", PublicScope,
                RegionalDatesSource, publicNote + " Для горлиц в источнике указана кольчатая.");
            InsertPeriods(db, "Фазан", "2026-08-15", "2026-12-31", PublicScope,
                RegionalDatesSource, publicNote + " Только самцы. Сверяй перечень угодий и количество особей по приказу № 503 с изменениями.");
        }

        private static void SeedRegionalReference(SQLiteConnection db)
        {
            Execute(db, @"INSERT INTO Seasons(AnimalId,StartDate,EndDate,Region,SourceUrl,Conditions)
 SELECT AnimalId,StartDate,EndDate,@p0,SourceUrl,Conditions FROM Seasons WHERE Region=@p1",
                RegionalScope, PublicScope);
            const string basic = "Общий справочный период. Сверяй конкретное угодье, разрешение, зону охраны и местные ограничения.";
            const string quota = "Общий справочный период. Для копытных и медведя проверь квоту и разрешение по конкретному угодью.";
            var rows = new[]
            {
                new[] { "Кабан", "2026-06-01", "2027-02-28", basic },
                new[] { "Косуля европейская|Кавказский благородный олень|Европейский благородный олень", "2026-10-01", "2027-01-10", quota + " Все половозрастные группы." },
                new[] { "Пятнистый олень", "2026-10-01", "2027-01-10", quota + " В перечне лимитов постановления № 493 на этот сезон пятнистый олень не указан." },
                new[] { "Косуля европейская", "2026-07-15", "2026-08-15", quota + " Только взрослые самцы." },
                new[] { "Косуля европейская", "2027-05-20", "2027-06-20", quota + " Только взрослые самцы." },
                new[] { "Кавказский благородный олень|Европейский благородный олень|Пятнистый олень", "2026-09-01", "2026-09-30", quota + " Только взрослые самцы." },
                new[] { "Тур кавказский", "2026-08-01", "2026-11-30", quota + " Квоты приведены в приложении 7 постановления № 493." },
                new[] { "Бурый медведь", "2026-10-01", "2026-12-31", quota + " Действуют ограничения по полу и возрасту." },
                new[] { "Бурый медведь", "2027-03-21", "2027-05-30", quota + " Действуют ограничения по полу и возрасту." },
                new[] { "Заяц-русак|Енотовидная собака|Лисица", "2026-09-15", "2027-02-28", basic },
                new[] { "Волк|Шакал", "2026-08-01", "2027-03-31", basic + " Даты конкретного угодья могут отличаться." },
                new[] { "Белка|Енот-полоскун|Куница лесная|Куница каменная|Хорь лесной|Хорь степной|Ласка", "2026-10-15", "2027-02-11", basic },
                new[] { "Ондатра|Водяная полёвка", "2026-11-01", "2027-02-28", basic },
                new[] { "Сурок", "2026-06-15", "2026-09-30", basic + " Источник указывает байбака." },
                new[] { "Барсук", "2026-08-15", "2026-10-31", basic + " Сверяй вид и применимую квоту." }
            };
            foreach (var row in rows)
                InsertPeriods(db, row[0], row[1], row[2], RegionalScope, RegionalDatesSource, row[3]);
        }

        private static void InsertPeriods(SQLiteConnection db, string names, string start, string end,
            string scope, string source, string conditions)
        {
            foreach (string name in names.Split('|'))
                Execute(db, @"INSERT INTO Seasons(AnimalId,StartDate,EndDate,Region,SourceUrl,Conditions)
 SELECT Id,@p1,@p2,@p3,@p4,@p5 FROM Animals WHERE Name=@p0", name, start, end, scope, source, conditions);
        }

        private const string AnimalCatalogSource = "Краснодарский край. Приложение к постановлению, пункт 2. Сроки в этом справочнике не проверены.";

        private static void UpdateAnimalCatalog(SQLiteConnection db)
        {
            // Remove the synthetic seasons from the previous test catalog.
            Execute(db, "DELETE FROM Seasons WHERE Region=@p0", "Учебный регион");
            RenameDemoAnimal(db,"Утка","Утки");
            RenameDemoAnimal(db,"Заяц","Заяц-русак");


            // Retain group names where the source lists birds collectively.
            var animals = new[]
            {
                new[] { "Кабан", "Дикие копытные животные" },
                new[] { "Косуля европейская", "Дикие копытные животные" },
                new[] { "Кавказский благородный олень", "Дикие копытные животные" },
                new[] { "Европейский благородный олень", "Дикие копытные животные" },
                new[] { "Пятнистый олень", "Дикие копытные животные" },
                new[] { "Тур кавказский", "Дикие копытные животные" },
                new[] { "Заяц-русак", "Пушные животные" },
                new[] { "Енотовидная собака", "Пушные животные" },
                new[] { "Лисица", "Пушные животные" },
                new[] { "Ондатра", "Пушные животные" },
                new[] { "Водяная полёвка", "Пушные животные" },
                new[] { "Белка", "Пушные животные" },
                new[] { "Куница лесная", "Пушные животные" },
                new[] { "Куница каменная", "Пушные животные" },
                new[] { "Хорь лесной", "Пушные животные" },
                new[] { "Хорь степной", "Пушные животные" },
                new[] { "Ласка", "Пушные животные" },
                new[] { "Енот-полоскун", "Пушные животные" },
                new[] { "Сурок", "Пушные животные" },
                new[] { "Барсук", "Пушные животные" },
                new[] { "Бурый медведь", "Бурый медведь, волк, шакал" },
                new[] { "Волк", "Бурый медведь, волк, шакал" },
                new[] { "Шакал", "Бурый медведь, волк, шакал" },
                new[] { "Гуси", "Водоплавающая дичь" },
                new[] { "Утки", "Водоплавающая дичь" },
                new[] { "Лысуха", "Водоплавающая дичь" },
                new[] { "Камышница", "Водоплавающая дичь" },
                new[] { "Дупели", "Болотно-луговая дичь" },
                new[] { "Бекасы", "Болотно-луговая дичь" },
                new[] { "Гаршнеп", "Болотно-луговая дичь" },
                new[] { "Турухтан", "Болотно-луговая дичь" },
                new[] { "Травник", "Болотно-луговая дичь" },
                new[] { "Чибис", "Болотно-луговая дичь" },
                new[] { "Тулес", "Болотно-луговая дичь" },
                new[] { "Хрустан", "Болотно-луговая дичь" },
                new[] { "Улиты", "Болотно-луговая дичь" },
                new[] { "Веретенники", "Болотно-луговая дичь" },
                new[] { "Кроншнепы", "Болотно-луговая дичь" },
                new[] { "Мородунка", "Болотно-луговая дичь" },
                new[] { "Камнешарка", "Болотно-луговая дичь" },
                new[] { "Коростель", "Болотно-луговая дичь" },
                new[] { "Пастушок", "Болотно-луговая дичь" },
                new[] { "Обыкновенный погоныш", "Болотно-луговая дичь" },
                new[] { "Фазан", "Степная и полевая дичь" },
                new[] { "Перепел", "Степная и полевая дичь" },
                new[] { "Голуби", "Степная и полевая дичь" },
                new[] { "Горлицы", "Степная и полевая дичь" },
                new[] { "Вальдшнеп", "Боровая дичь" },
            };
            foreach (var animal in animals)
            {
                Execute(db,"INSERT INTO Animals(Name,Category,Description) SELECT @p0,@p1,@p2 WHERE NOT EXISTS(SELECT 1 FROM Animals WHERE Name=@p0)",
                    animal[0],animal[1],AnimalCatalogSource);
                Execute(db,"UPDATE Animals SET Category=@p1,Description=@p2 WHERE Name=@p0",
                    animal[0],animal[1],AnimalCatalogSource);
            }
        }

        private static void RenameDemoAnimal(SQLiteConnection db,string oldName,string newName)
        {
            Execute(db,@"UPDATE Animals SET Name=@p1 WHERE Name=@p0 AND Description='Демонстрационная запись'
 AND NOT EXISTS(SELECT 1 FROM Animals WHERE Name=@p1)",oldName,newName);
        }

        private static void RenameLegacyTables(SQLiteConnection db)
        {
            foreach (string name in new[] { "Profile", "Animals", "Weapons", "Seasons", "Trophies" })
                Execute(db, "ALTER TABLE " + name + " RENAME TO Legacy" + name);
        }

        private static void ImportLegacy(SQLiteConnection db)
        {
            // Keep the original rows, including old profiles missing IssueDate, for recovery.
            Execute(db, @"
INSERT INTO Animals(Id,Name,Category) SELECT Id,Name,'Не указана' FROM LegacyAnimals;
INSERT INTO Weapons(Id,Name,Type) SELECT Id,Name,'Не указан' FROM LegacyWeapons;
INSERT INTO Seasons(Id,AnimalId,StartDate,EndDate) SELECT Id,AnimalId,StartDate,EndDate FROM LegacySeasons;
INSERT INTO Profile(Id,FullName,LicenseNumber,IssueDate,Experience)
 SELECT Id,FullName,LicenseNumber,COALESCE(IssueDate,'1900-01-01'),MAX(0,COALESCE(Experience,0))
 FROM LegacyProfile WHERE length(trim(FullName))>0 AND length(trim(LicenseNumber))>0
 AND (Id IN (SELECT ProfileId FROM LegacyTrophies) OR
 Id=(SELECT max(p.Id) FROM LegacyProfile p WHERE p.LicenseNumber=LegacyProfile.LicenseNumber));
INSERT INTO Trophies(Id,ProfileId,AnimalId,WeaponId,HarvestDate,Weight,Location)
 SELECT t.Id,t.ProfileId,s.AnimalId,t.WeaponId,t.HarvestDate,
 CASE WHEN t.Weight>0 THEN t.Weight END,'Не указано'
 FROM LegacyTrophies t LEFT JOIN LegacySeasons s ON s.Id=t.SeasonId;");
        }

        private static SQLiteCommand Command(SQLiteConnection db, string sql, params object[] args)
        {
            var cmd = new SQLiteCommand(sql, db);
            for (int i = 0; i < args.Length; i++)
                cmd.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
            return cmd;
        }

        private static object Scalar(SQLiteConnection db, string sql, params object[] args)
        {
            using (var cmd = Command(db, sql, args)) return cmd.ExecuteScalar();
        }

        private static int Execute(SQLiteConnection db, string sql, params object[] args)
        {
            using (var cmd = Command(db, sql, args)) return cmd.ExecuteNonQuery();
        }

        private DataTable Query(string sql, params object[] args)
        {
            using (var db = Open())
            using (var cmd = Command(db, sql, args))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        internal DataRow Profile()
        {
            var table = Query(@"SELECT * FROM Profile ORDER BY
 CASE WHEN EXISTS(SELECT 1 FROM Trophies t WHERE t.ProfileId=Profile.Id) THEN 0 ELSE 1 END, Id DESC LIMIT 1");
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        internal void SaveProfile(long? id, string name, string license, DateTime issueDate, int experience)
        {
            string date = issueDate.ToString(DateFormat, CultureInfo.InvariantCulture);
            using (var db = Open())
            using (var tx = db.BeginTransaction())
            {
                if (!id.HasValue && Convert.ToInt32(Scalar(db, "SELECT count(*) FROM Profile")) != 0)
                    throw new InvalidOperationException("Профиль изменён в другом окне. Откройте его повторно.");
                if (Convert.ToInt32(Scalar(db, "SELECT count(*) FROM Profile WHERE LicenseNumber=@p0 AND Id<>@p1", license, id ?? -1)) != 0)
                    throw new InvalidOperationException("Этот номер билета уже используется.");
                if (id.HasValue)
                    Execute(db, "UPDATE Profile SET FullName=@p0,LicenseNumber=@p1,IssueDate=@p2,Experience=@p3 WHERE Id=@p4", name,license,date,experience,id.Value);
                else
                    Execute(db, "INSERT INTO Profile(FullName,LicenseNumber,IssueDate,Experience) VALUES(@p0,@p1,@p2,@p3)", name,license,date,experience);
                tx.Commit();
            }
        }

        internal DataTable Animals()
        {
            return Query("SELECT Id,Name FROM Animals WHERE VisibleInHuntingCatalog=1 ORDER BY Name");
        }

        internal DataTable Weapons()
        {
            return Query("SELECT Id,Name FROM Weapons WHERE (Description IS NULL OR Description<>'Учебная запись') ORDER BY Name");
        }

        internal DataTable Reference(bool animals, string filter, string seasonScope = SeasonScope)
        {
            DataTable rows;
            if (animals)
                rows = Query(@"SELECT Name AS [Животное], Category AS [Категория],
 CASE WHEN Description=@p0 THEN 'Краснодарский край' ELSE '—' END AS [Регион],
 COALESCE(p.Starts,'—') AS [Начало сезона], COALESCE(p.Ends,'—') AS [Окончание сезона],
 CASE WHEN p.Starts IS NULL THEN 'Нет данных'
      WHEN p.InPeriod=1 THEN 'Сегодня входит в период'
      ELSE 'Вне внесённых периодов' END AS [Сегодня]
 FROM Animals a LEFT JOIN (
   SELECT AnimalId,group_concat(strftime('%d.%m.%Y',StartDate), char(10)) AS Starts,
          group_concat(strftime('%d.%m.%Y',EndDate), char(10)) AS Ends,
          max(CASE WHEN @p2 BETWEEN StartDate AND EndDate THEN 1 ELSE 0 END) AS InPeriod
   FROM (SELECT AnimalId,StartDate,EndDate FROM Seasons WHERE SourceUrl IS NOT NULL AND Region=@p1 ORDER BY AnimalId,StartDate,EndDate)
   GROUP BY AnimalId
 ) p ON p.AnimalId=a.Id
 WHERE a.VisibleInHuntingCatalog=1 ORDER BY Category,Name",
                    AnimalCatalogSource, seasonScope, DateTime.Today.ToString(DateFormat, CultureInfo.InvariantCulture));
            else
                rows = Query(@"SELECT Name AS [Название],Type AS [Тип],
 COALESCE(NULLIF(trim(Caliber),''),'Не подтверждён') AS [Калибр],Description AS [Описание],
 COALESCE(NULLIF(trim(DocumentationUrl),''),'Документ производителя не найден') AS [" + DocumentationColumn + @"] FROM Weapons
 WHERE Description IS NULL OR Description<>'Учебная запись' ORDER BY Name");

            filter = filter.Trim();
            if (filter.Length == 0) return rows;
            for (int i = rows.Rows.Count - 1; i >= 0; i--)
            {
                var row = rows.Rows[i];
                if (!Matches(row[0], filter) && !Matches(row[1], filter)
                    && !(animals && Matches(row[2], filter)))
                    rows.Rows.RemoveAt(i);
            }
            return rows;
        }

        internal static bool Matches(object value, string filter)
        {
            return Convert.ToString(value).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal DataTable Trophies(long profileId)
        {
            return Query(@"SELECT t.Id, a.Name AS [Животное], strftime('%d.%m.%Y',t.HarvestDate) AS [Дата],
 t.Weight AS [Вес, кг],t.Location AS [Место],t.PhotoPath AS [Фото], w.Name AS [Оружие],t.Notes AS [Заметки],
 t.HarvestDate AS SortDate,t.AnimalId,t.WeaponId
 FROM Trophies t JOIN Animals a ON a.Id=t.AnimalId LEFT JOIN Weapons w ON w.Id=t.WeaponId
 WHERE t.ProfileId=@p0 ORDER BY t.HarvestDate DESC,t.Id DESC",profileId);
        }

        internal DataTable PublishedSeasons(string animal, string seasonScope = SeasonScope)
        {
            return Query(@"SELECT strftime('%d.%m.%Y',s.StartDate),strftime('%d.%m.%Y',s.EndDate),s.Region,s.Conditions,s.SourceUrl
 FROM Seasons s JOIN Animals a ON a.Id=s.AnimalId
 WHERE a.Name=@p0 AND s.SourceUrl IS NOT NULL AND s.Region=@p1 ORDER BY s.StartDate,s.EndDate", animal, seasonScope);
        }

        internal string[] Regions(long animalId)
        {
            var table = Query("SELECT DISTINCT Region FROM Seasons WHERE AnimalId=@p0 AND SourceUrl IS NOT NULL ORDER BY Region",animalId);
            var result = new string[table.Rows.Count];
            for (int i = 0; i < result.Length; i++) result[i] = (string)table.Rows[i][0];
            return result;
        }

        internal string SeasonStatus(long animalId, DateTime date, string region)
        {
            using (var db = Open())
            {
                if (string.IsNullOrEmpty(region))
                    return "В справочнике нет данных для проверки сезона.";
                bool hit = Convert.ToInt32(Scalar(db, @"SELECT EXISTS(SELECT 1 FROM Seasons
 WHERE AnimalId=@p0 AND Region=@p1 AND SourceUrl IS NOT NULL AND @p2 BETWEEN StartDate AND EndDate)", animalId,region,date.ToString(DateFormat,CultureInfo.InvariantCulture))) != 0;
                return hit ? "Дата совпадает с внесённым периодом для выбранной территории. Проверь условия." : "Дата вне внесённых периодов для выбранной территории.";
            }
        }

        internal void AddTrophy(long profileId, long animalId, long? weaponId, DateTime date, decimal weight, string location, string photo, string notes)
        {
            // Bind typed values and check catalogue eligibility in the same write.
            using (var db = Open())
            {
                int inserted = Execute(db, @"INSERT INTO Trophies(ProfileId,AnimalId,WeaponId,HarvestDate,Weight,Location,PhotoPath,Notes)
 SELECT @p0,Id,@p2,@p3,@p4,@p5,@p6,@p7 FROM Animals WHERE Id=@p1 AND VisibleInHuntingCatalog=1",
                    profileId,animalId,weaponId,date.ToString(DateFormat,CultureInfo.InvariantCulture),
                    Convert.ToDouble(weight),location,photo,notes);
                if (inserted == 0)
                    throw new InvalidOperationException("Эта позиция недоступна для добавления в журнал.");
            }
        }

        internal void UpdateTrophy(long profileId, long trophyId, long animalId, long? weaponId,
            DateTime date, decimal weight, string location, string photo, string notes)
        {
            using (var db = Open())
                Execute(db, @"UPDATE Trophies SET AnimalId=@p2,WeaponId=@p3,HarvestDate=@p4,
 Weight=@p5,Location=@p6,PhotoPath=@p7,Notes=@p8 WHERE ProfileId=@p0 AND Id=@p1",
                    profileId, trophyId, animalId, weaponId, date.ToString(DateFormat, CultureInfo.InvariantCulture),
                    Convert.ToDouble(weight), location, photo, notes);
        }

        internal void DeleteProfile(long profileId)
        {
            using (var db = Open())
                Execute(db, "DELETE FROM Profile WHERE Id=@p0", profileId);
        }

        internal void DeleteTrophy(long profileId, long trophyId)
        {
            using (var db = Open())
                Execute(db,"DELETE FROM Trophies WHERE ProfileId=@p0 AND Id=@p1",profileId,trophyId);
        }

        internal void Backup(string path)
        {
            using (var db = Open())
            {
                // Create a consistent snapshot before replacing any existing destination.
                var dir = Path.GetDirectoryName(path);
                var temp = Path.Combine(dir, ".hunter-" + Guid.NewGuid().ToString("N") + ".db");
                try
                {
                    using (var target = new SQLiteConnection(new SQLiteConnectionStringBuilder { DataSource=temp, Version=3 }.ToString()))
                    {
                        target.Open();
                        db.BackupDatabase(target, "main", "main", -1, null, 0);
                    }
                    if (File.Exists(path)) File.Replace(temp,path,null);
                    else File.Move(temp,path);
                }
                finally
                {
                    if (File.Exists(temp)) File.Delete(temp);
                }
            }
        }
    }
}
