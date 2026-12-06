using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class TrophyEntryForm : Form
    {
        private readonly DatabaseHelper db;
        private readonly long profile;
        private readonly DataRowView existing;

        public TrophyEntryForm()
        {
            InitializeComponent();
        }

        internal TrophyEntryForm(DatabaseHelper db, long profile, DataRowView existing = null) : this()
        {
            this.db = db;
            this.profile = profile;
            this.existing = existing;
            FormStyle.ApplyIcon(this);
            Text = existing == null ? "Добавление трофея" : "Редактирование трофея";
            date.MaxDate = DateTime.Today;
            browseButton.Click += delegate { FormStyle.Try(this, Browse); };
            saveButton.Click += delegate { FormStyle.Try(this, Save); };

            var animals=db.Animals();
            if (existing != null) AddHistoricalChoice(animals, existing["AnimalId"], existing["Животное"]);
            animal.DisplayMember="Name";
            animal.ValueMember="Id";
            animal.DataSource=animals;
            animal.SelectedIndex=-1;
            var weapons=db.Weapons();
            if (existing != null) AddHistoricalChoice(weapons, existing["WeaponId"], existing["Оружие"]);
            var none=weapons.NewRow();
            none["Id"]=0;
            none["Name"]="Не указано";
            weapons.Rows.InsertAt(none,0);
            weapon.DisplayMember="Name";
            weapon.ValueMember="Id";
            weapon.DataSource=weapons;
            if (existing != null)
            {
                animal.SelectedValue = Convert.ToInt64(existing["AnimalId"]);
                weapon.SelectedValue = existing["WeaponId"] == DBNull.Value ? 0L : Convert.ToInt64(existing["WeaponId"]);
                var oldDate = DateTime.ParseExact((string)existing["SortDate"], DatabaseHelper.DateFormat, CultureInfo.InvariantCulture);
                if (oldDate > date.MaxDate) date.MaxDate = oldDate;
                date.Value = oldDate;
                if (existing["Вес, кг"] != DBNull.Value)
                {
                    decimal oldWeight = Convert.ToDecimal(existing["Вес, кг"]);
                    weight.Maximum = Math.Max(weight.Maximum, oldWeight);
                    weight.Value = oldWeight;
                }
                location.Text = Convert.ToString(existing["Место"]);
                photo.Text = Convert.ToString(existing["Фото"]);
                notes.Text = Convert.ToString(existing["Заметки"]);
                RefreshRegions();
            }
            animal.SelectionChangeCommitted+=delegate { FormStyle.Try(this,RefreshRegions); };
            region.SelectedIndexChanged+=delegate { FormStyle.Try(this,RefreshSeason); };
            date.ValueChanged+=delegate { FormStyle.Try(this,RefreshSeason); };
        }

        private static void AddHistoricalChoice(DataTable table, object id, object name)
        {
            if (id == DBNull.Value) return;
            foreach (DataRow row in table.Rows)
                if (Convert.ToInt64(row["Id"]) == Convert.ToInt64(id)) return;
            table.Rows.Add(id, Convert.ToString(name));
        }

        private void RefreshRegions()
        {
            if (animal.SelectedValue==null) return;
            region.DataSource=db.Regions(Convert.ToInt64(animal.SelectedValue));
            RefreshSeason();
        }

        private void RefreshSeason()
        {
            if (animal.SelectedValue==null) return;
            status.Text=db.SeasonStatus(Convert.ToInt64(animal.SelectedValue),date.Value,Convert.ToString(region.SelectedItem));
        }

        private void Browse()
        {
            using (var dialog=new OpenFileDialog{Filter="Фотографии|*.jpg;*.jpeg;*.png;*.bmp;*.gif",CheckFileExists=true})
                if (dialog.ShowDialog(this)==DialogResult.OK)
                {
                    if (dialog.FileName.Length>photo.MaxLength)
                        throw new InvalidOperationException("Путь слишком длинный. Выбери фото в другой папке.");
                    photo.Text=dialog.FileName;
                }
        }

        private void Save()
        {
            if (animal.SelectedIndex<0 || weight.Value<=0 || string.IsNullOrWhiteSpace(location.Text))
            {
                MessageBox.Show(this,"Выбери животное, введи вес больше нуля и укажи место.",Text);
                return;
            }
            string path=string.IsNullOrWhiteSpace(photo.Text)?null:Path.GetFullPath(photo.Text.Trim());
            if (path!=null && (existing == null || path != Convert.ToString(existing["Фото"]))
                && (path.Length>photo.MaxLength || !File.Exists(path)))
            {
                MessageBox.Show(this,"Фотография недоступна или путь слишком длинный.",Text);
                return;
            }
            long weaponId=Convert.ToInt64(weapon.SelectedValue);
            long animalId=Convert.ToInt64(animal.SelectedValue);
            long? selectedWeapon=weaponId==0 ? (long?)null : weaponId;
            string note=string.IsNullOrWhiteSpace(notes.Text) ? null : notes.Text.Trim();
            if (existing == null)
                db.AddTrophy(profile,animalId,selectedWeapon,date.Value,weight.Value,location.Text.Trim(),path,note);
            else
                db.UpdateTrophy(profile,Convert.ToInt64(existing["Id"]),animalId,selectedWeapon,date.Value,
                    weight.Value,location.Text.Trim(),path,note);
            DialogResult=DialogResult.OK;
        }
    }
}
