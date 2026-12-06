using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class MainForm : Form
    {
        internal bool LogoutRequested { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        internal MainForm(DatabaseHelper db, string path, string login) : this()
        {
            FormStyle.ApplyIcon(this);
            accountLabel.Text = "Аккаунт: " + login;
            var chatController = new RoomChat(address, nick, input, history, members, status, connect, send, login);
            Disposed += delegate { chatController.Dispose(); };
            home.ClientSizeChanged += delegate { ResizeHomeCards(); };
            ResizeHomeCards();

            Action openProfile=delegate { using (var form=new ProfileForm(db)) form.ShowDialog(this); };
            Action openAnimals=delegate { using (var form=new ReferenceForm(db,true)) form.ShowDialog(this); };
            Action openWeapons=delegate { using (var form=new ReferenceForm(db,false)) form.ShowDialog(this); };
            Action openJournal=delegate
            {
                var profile=db.Profile();
                if (profile==null)
                {
                    MessageBox.Show(this,"Сначала сохрани профиль охотника.",Text);
                    openProfile();
                    profile=db.Profile();
                }
                if (profile!=null)
                    using (var form=new TrophyForm(db,Convert.ToInt64(profile["Id"]))) form.ShowDialog(this);
            };

            Bind(menuProfile,openProfile);
            Bind(menuAnimals,openAnimals);
            Bind(menuWeapons,openWeapons);
            Bind(menuJournal,openJournal);
            Bind(menuScan,delegate { using (var form=new InspectorForm()) form.ShowDialog(this); });
            Bind(menuPassword,delegate { using (var form=new AccountForm(db,path,true)) form.ShowDialog(this); });
            Bind(menuBackup,delegate
            {
                using (var dialog = new SaveFileDialog { Filter="База SQLite (*.db)|*.db", FileName="hunting-backup.db" })
                {
                    if (dialog.ShowDialog(this)!=DialogResult.OK) return;
                    if (string.Equals(Path.GetFullPath(dialog.FileName),path,StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Выбери другое имя файла для резервной копии.");
                    db.Backup(dialog.FileName);
                    MessageBox.Show(this,"Резервная копия сохранена.",Text);
                }
            });
            Bind(menuLogout,delegate { LogoutRequested=true; Close(); });
            Bind(homeProfile,openProfile);
            Bind(homeAnimals,openAnimals);
            Bind(homeWeapons,openWeapons);
            Bind(homeJournal,openJournal);
            WindowState = FormWindowState.Maximized;
        }

        private void Bind(Button button, Action action)
        {
            button.Click += delegate { FormStyle.Try(this, action); };
        }

        private void ResizeHomeCards()
        {
            var width = Math.Max(120, Math.Min(440, home.ClientSize.Width - home.Padding.Horizontal - 22));
            homeProfile.Width = homeAnimals.Width = homeWeapons.Width = homeJournal.Width = width;
        }
    }

    internal static class FormStyle
    {
        internal static readonly Color Olive=Color.FromArgb(42,56,35);
        internal static readonly Color Surface=Color.FromArgb(247,248,243);

        private static readonly Lazy<Icon> AppIcon = new Lazy<Icon>(delegate
        {
            using (var stream = typeof(FormStyle).Assembly.GetManifestResourceStream("HunterHelper.HunterHelper.ico"))
            using (var icon = new Icon(stream))
                return (Icon)icon.Clone();
        });
        internal static void ApplyIcon(Form form)
        {
            form.Icon = AppIcon.Value;
        }

        internal static void Setup(Form form,string title,int width,int height)
        {
            form.Text=title;
            form.Icon=AppIcon.Value;
            form.StartPosition=FormStartPosition.CenterScreen;
            form.ClientSize=new Size(width,height);
            form.MinimumSize=new Size(Math.Min(width,600),Math.Min(height,400));
            form.Font=new Font("Segoe UI",11);
            form.AutoScaleMode=AutoScaleMode.Font;
            form.BackColor=Surface;
        }

        internal static Button Button(string title,EventHandler click)
        {
            var button=new Button { Text=title,AutoSize=true,Height=42,MinimumSize=new Size(0,38),
                Padding=new Padding(9,2,9,2),Margin=new Padding(4) };
            button.FlatStyle=FlatStyle.Flat;
            button.FlatAppearance.BorderColor=Color.FromArgb(200,208,195);
            button.BackColor=Color.White;
            button.ForeColor=Olive;
            button.Click+=click;
            return button;
        }

        internal static FlowLayoutPanel Bar()
        {
            return new FlowLayoutPanel { Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(8),WrapContents=true };
        }

        internal static DataGridView Grid()
        {
            return new DataGridView {
                Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
                MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,RowHeadersVisible=false,
                BackgroundColor=Color.White,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None,RowTemplate={Height=31},
                EnableHeadersVisualStyles=false,
                ColumnHeadersDefaultCellStyle={BackColor=Olive,ForeColor=Color.White},
                DefaultCellStyle={SelectionBackColor=Color.FromArgb(89,107,72),SelectionForeColor=Color.White},
                AlternatingRowsDefaultCellStyle={BackColor=Color.FromArgb(243,248,245)}
            };
        }

        internal static TableLayoutPanel Fields(int width)
        {
            var table=new TableLayoutPanel { Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(12),ColumnCount=2 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,width));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            return table;
        }

        internal static void Field(TableLayoutPanel table,string label,Control input)
        {
            int row=table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.Controls.Add(new Label{Text=label,AutoSize=true,Anchor=AnchorStyles.Left,Margin=new Padding(4,8,4,8)},0,row);
            input.Anchor=AnchorStyles.Left|AnchorStyles.Right;
            input.Margin=new Padding(4,5,4,5);
            table.Controls.Add(input,1,row);
        }

        internal static void Try(IWin32Window owner,Action action)
        {
            try { action(); }
            catch (Exception error)
            {
                MessageBox.Show(owner,"Не удалось выполнить действие.\n\n"+error.Message,"Охотничий помощник",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
