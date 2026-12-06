using System.Drawing;
using System.Windows.Forms;

namespace HunterHelper
{
    public sealed partial class MainForm
    {
        private Panel workspace;
        private FlowLayoutPanel menu;
        private Label appHeading;
        private TableLayoutPanel columns;
        private Panel right;
        private Panel roomChat;
        private TableLayoutPanel layout;
        private Label title;
        private TableLayoutPanel connection;
        private Label addressLabel;
        private Label nickLabel;
        private TextBox address;
        private TextBox nick;
        private Button connect;
        private Label status;
        private TableLayoutPanel chat;
        private Label messagesLabel;
        private Label membersLabel;
        private RichTextBox history;
        private ListBox members;
        private TableLayoutPanel composer;
        private TextBox input;
        private Button send;
        private FlowLayoutPanel home;
        private Label mainHeading;
        private Label accountLabel;
        private Button menuProfile;
        private Button menuAnimals;
        private Button menuWeapons;
        private Button menuJournal;
        private Button menuScan;
        private Button menuPassword;
        private Button menuBackup;
        private Button menuLogout;
        private Button homeProfile;
        private Button homeAnimals;
        private Button homeWeapons;
        private Button homeJournal;

        private void InitializeComponent()
        {
            this.workspace = new System.Windows.Forms.Panel();
            this.columns = new System.Windows.Forms.TableLayoutPanel();
            this.right = new System.Windows.Forms.Panel();
            this.roomChat = new System.Windows.Forms.Panel();
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.title = new System.Windows.Forms.Label();
            this.connection = new System.Windows.Forms.TableLayoutPanel();
            this.addressLabel = new System.Windows.Forms.Label();
            this.nickLabel = new System.Windows.Forms.Label();
            this.address = new System.Windows.Forms.TextBox();
            this.nick = new System.Windows.Forms.TextBox();
            this.connect = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.chat = new System.Windows.Forms.TableLayoutPanel();
            this.messagesLabel = new System.Windows.Forms.Label();
            this.membersLabel = new System.Windows.Forms.Label();
            this.history = new System.Windows.Forms.RichTextBox();
            this.members = new System.Windows.Forms.ListBox();
            this.composer = new System.Windows.Forms.TableLayoutPanel();
            this.input = new System.Windows.Forms.TextBox();
            this.send = new System.Windows.Forms.Button();
            this.home = new System.Windows.Forms.FlowLayoutPanel();
            this.mainHeading = new System.Windows.Forms.Label();
            this.accountLabel = new System.Windows.Forms.Label();
            this.homeProfile = new System.Windows.Forms.Button();
            this.homeAnimals = new System.Windows.Forms.Button();
            this.homeWeapons = new System.Windows.Forms.Button();
            this.homeJournal = new System.Windows.Forms.Button();
            this.menu = new System.Windows.Forms.FlowLayoutPanel();
            this.appHeading = new System.Windows.Forms.Label();
            this.menuProfile = new System.Windows.Forms.Button();
            this.menuAnimals = new System.Windows.Forms.Button();
            this.menuWeapons = new System.Windows.Forms.Button();
            this.menuJournal = new System.Windows.Forms.Button();
            this.menuScan = new System.Windows.Forms.Button();
            this.menuPassword = new System.Windows.Forms.Button();
            this.menuBackup = new System.Windows.Forms.Button();
            this.menuLogout = new System.Windows.Forms.Button();
            this.workspace.SuspendLayout();
            this.columns.SuspendLayout();
            this.right.SuspendLayout();
            this.roomChat.SuspendLayout();
            this.layout.SuspendLayout();
            this.connection.SuspendLayout();
            this.chat.SuspendLayout();
            this.composer.SuspendLayout();
            this.home.SuspendLayout();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // workspace
            // 
            this.workspace.Controls.Add(this.columns);
            this.workspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspace.Location = new System.Drawing.Point(245, 0);
            this.workspace.Name = "workspace";
            this.workspace.Size = new System.Drawing.Size(967, 620);
            this.workspace.TabIndex = 0;
            // 
            // columns
            // 
            this.columns.ColumnCount = 2;
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51F));
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49F));
            this.columns.Controls.Add(this.right, 1, 0);
            this.columns.Controls.Add(this.home, 0, 0);
            this.columns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columns.Location = new System.Drawing.Point(0, 0);
            this.columns.Name = "columns";
            this.columns.RowCount = 1;
            this.columns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columns.Size = new System.Drawing.Size(967, 620);
            this.columns.TabIndex = 0;
            // 
            // right
            // 
            this.right.Controls.Add(this.roomChat);
            this.right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.right.Location = new System.Drawing.Point(496, 3);
            this.right.Name = "right";
            this.right.Padding = new System.Windows.Forms.Padding(0, 20, 16, 16);
            this.right.Size = new System.Drawing.Size(468, 614);
            this.right.TabIndex = 0;
            // 
            // roomChat
            // 
            this.roomChat.AccessibleName = "Комната справочника";
            this.roomChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(235)))));
            this.roomChat.Controls.Add(this.layout);
            this.roomChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roomChat.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.roomChat.Location = new System.Drawing.Point(0, 20);
            this.roomChat.Name = "roomChat";
            this.roomChat.Padding = new System.Windows.Forms.Padding(12);
            this.roomChat.Size = new System.Drawing.Size(452, 578);
            this.roomChat.TabIndex = 0;
            // 
            // layout
            // 
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.title, 0, 0);
            this.layout.Controls.Add(this.connection, 0, 1);
            this.layout.Controls.Add(this.status, 0, 2);
            this.layout.Controls.Add(this.chat, 0, 3);
            this.layout.Controls.Add(this.composer, 0, 4);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(12, 12);
            this.layout.Name = "layout";
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.layout.Size = new System.Drawing.Size(428, 554);
            this.layout.TabIndex = 0;
            // 
            // title
            // 
            this.title.Dock = System.Windows.Forms.DockStyle.Fill;
            this.title.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.title.Location = new System.Drawing.Point(3, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(422, 29);
            this.title.TabIndex = 0;
            this.title.Text = "Комната справочника";
            // 
            // connection
            // 
            this.connection.ColumnCount = 3;
            this.connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.connection.Controls.Add(this.addressLabel, 0, 0);
            this.connection.Controls.Add(this.nickLabel, 1, 0);
            this.connection.Controls.Add(this.address, 0, 1);
            this.connection.Controls.Add(this.nick, 1, 1);
            this.connection.Controls.Add(this.connect, 2, 1);
            this.connection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connection.Location = new System.Drawing.Point(0, 29);
            this.connection.Margin = new System.Windows.Forms.Padding(0);
            this.connection.Name = "connection";
            this.connection.RowCount = 2;
            this.connection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.connection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.connection.Size = new System.Drawing.Size(428, 67);
            this.connection.TabIndex = 1;
            // 
            // addressLabel
            // 
            this.addressLabel.AutoSize = true;
            this.addressLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addressLabel.Location = new System.Drawing.Point(3, 0);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.Size = new System.Drawing.Size(187, 26);
            this.addressLabel.TabIndex = 0;
            this.addressLabel.Text = "Сервер";
            this.addressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nickLabel
            // 
            this.nickLabel.AutoSize = true;
            this.nickLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nickLabel.Location = new System.Drawing.Point(196, 0);
            this.nickLabel.Name = "nickLabel";
            this.nickLabel.Size = new System.Drawing.Size(134, 26);
            this.nickLabel.TabIndex = 1;
            this.nickLabel.Text = "Имя";
            this.nickLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // address
            // 
            this.address.AccessibleName = "Адрес сервера и порт";
            this.address.Dock = System.Windows.Forms.DockStyle.Fill;
            this.address.Location = new System.Drawing.Point(3, 29);
            this.address.Name = "address";
            this.address.Size = new System.Drawing.Size(187, 32);
            this.address.TabIndex = 2;
            this.address.Text = "127.0.0.1:4781";
            // 
            // nick
            // 
            this.nick.AccessibleName = "Имя в комнате";
            this.nick.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nick.Location = new System.Drawing.Point(196, 29);
            this.nick.MaxLength = 32;
            this.nick.Name = "nick";
            this.nick.Size = new System.Drawing.Size(134, 32);
            this.nick.TabIndex = 3;
            // 
            // connect
            // 
            this.connect.AutoSize = true;
            this.connect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.connect.Location = new System.Drawing.Point(336, 29);
            this.connect.MinimumSize = new System.Drawing.Size(74, 28);
            this.connect.Name = "connect";
            this.connect.Size = new System.Drawing.Size(89, 35);
            this.connect.TabIndex = 4;
            this.connect.Text = "Войти";
            // 
            // status
            // 
            this.status.AutoEllipsis = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Location = new System.Drawing.Point(3, 96);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(422, 24);
            this.status.TabIndex = 2;
            this.status.Text = "Не подключено";
            // 
            // chat
            // 
            this.chat.ColumnCount = 2;
            this.chat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.chat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.chat.Controls.Add(this.messagesLabel, 0, 0);
            this.chat.Controls.Add(this.membersLabel, 1, 0);
            this.chat.Controls.Add(this.history, 0, 1);
            this.chat.Controls.Add(this.members, 1, 1);
            this.chat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chat.Location = new System.Drawing.Point(0, 120);
            this.chat.Margin = new System.Windows.Forms.Padding(0);
            this.chat.Name = "chat";
            this.chat.RowCount = 2;
            this.chat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.chat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chat.Size = new System.Drawing.Size(428, 395);
            this.chat.TabIndex = 3;
            // 
            // messagesLabel
            // 
            this.messagesLabel.AutoSize = true;
            this.messagesLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messagesLabel.Location = new System.Drawing.Point(3, 0);
            this.messagesLabel.Name = "messagesLabel";
            this.messagesLabel.Size = new System.Drawing.Size(285, 26);
            this.messagesLabel.TabIndex = 0;
            this.messagesLabel.Text = "Переписка";
            // 
            // membersLabel
            // 
            this.membersLabel.AutoSize = true;
            this.membersLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.membersLabel.Location = new System.Drawing.Point(294, 0);
            this.membersLabel.Name = "membersLabel";
            this.membersLabel.Size = new System.Drawing.Size(131, 26);
            this.membersLabel.TabIndex = 1;
            this.membersLabel.Text = "В комнате";
            // 
            // history
            // 
            this.history.BackColor = System.Drawing.Color.White;
            this.history.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.history.DetectUrls = false;
            this.history.Dock = System.Windows.Forms.DockStyle.Fill;
            this.history.Location = new System.Drawing.Point(3, 29);
            this.history.Name = "history";
            this.history.ReadOnly = true;
            this.history.Size = new System.Drawing.Size(285, 363);
            this.history.TabIndex = 2;
            this.history.Text = "";
            // 
            // members
            // 
            this.members.Dock = System.Windows.Forms.DockStyle.Fill;
            this.members.HorizontalScrollbar = true;
            this.members.IntegralHeight = false;
            this.members.ItemHeight = 25;
            this.members.Location = new System.Drawing.Point(294, 29);
            this.members.Name = "members";
            this.members.Size = new System.Drawing.Size(131, 363);
            this.members.TabIndex = 3;
            // 
            // composer
            // 
            this.composer.ColumnCount = 2;
            this.composer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.composer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.composer.Controls.Add(this.input, 0, 0);
            this.composer.Controls.Add(this.send, 1, 0);
            this.composer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.composer.Location = new System.Drawing.Point(0, 515);
            this.composer.Margin = new System.Windows.Forms.Padding(0);
            this.composer.Name = "composer";
            this.composer.RowCount = 1;
            this.composer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.composer.Size = new System.Drawing.Size(428, 39);
            this.composer.TabIndex = 4;
            // 
            // input
            // 
            this.input.AccessibleName = "Сообщение или команда";
            this.input.Dock = System.Windows.Forms.DockStyle.Fill;
            this.input.Location = new System.Drawing.Point(3, 3);
            this.input.MaxLength = 1024;
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(299, 32);
            this.input.TabIndex = 0;
            // 
            // send
            // 
            this.send.AutoSize = true;
            this.send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.send.Location = new System.Drawing.Point(308, 3);
            this.send.Name = "send";
            this.send.Size = new System.Drawing.Size(117, 33);
            this.send.TabIndex = 1;
            this.send.Text = "Отправить";
            // 
            // home
            // 
            this.home.AutoScroll = true;
            this.home.Controls.Add(this.mainHeading);
            this.home.Controls.Add(this.accountLabel);
            this.home.Controls.Add(this.homeProfile);
            this.home.Controls.Add(this.homeAnimals);
            this.home.Controls.Add(this.homeWeapons);
            this.home.Controls.Add(this.homeJournal);
            this.home.Dock = System.Windows.Forms.DockStyle.Fill;
            this.home.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.home.Location = new System.Drawing.Point(3, 3);
            this.home.Name = "home";
            this.home.Padding = new System.Windows.Forms.Padding(30);
            this.home.Size = new System.Drawing.Size(487, 614);
            this.home.TabIndex = 1;
            this.home.WrapContents = false;
            // 
            // mainHeading
            // 
            this.mainHeading.AutoSize = true;
            this.mainHeading.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.mainHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.mainHeading.Location = new System.Drawing.Point(35, 34);
            this.mainHeading.Margin = new System.Windows.Forms.Padding(5, 4, 0, 9);
            this.mainHeading.Name = "mainHeading";
            this.mainHeading.Size = new System.Drawing.Size(199, 60);
            this.mainHeading.TabIndex = 0;
            this.mainHeading.Text = "Главная";
            // 
            // accountLabel
            // 
            this.accountLabel.AutoSize = true;
            this.accountLabel.Location = new System.Drawing.Point(38, 103);
            this.accountLabel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 26);
            this.accountLabel.Name = "accountLabel";
            this.accountLabel.Size = new System.Drawing.Size(80, 25);
            this.accountLabel.TabIndex = 1;
            this.accountLabel.Text = "Аккаунт";
            // 
            // homeProfile
            // 
            this.homeProfile.BackColor = System.Drawing.Color.White;
            this.homeProfile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(208)))), ((int)(((byte)(195)))));
            this.homeProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.homeProfile.Location = new System.Drawing.Point(35, 154);
            this.homeProfile.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.homeProfile.Name = "homeProfile";
            this.homeProfile.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.homeProfile.Size = new System.Drawing.Size(440, 68);
            this.homeProfile.TabIndex = 2;
            this.homeProfile.Text = "Профиль охотника\nДанные билета и QR-код";
            this.homeProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeProfile.UseVisualStyleBackColor = false;
            // 
            // homeAnimals
            // 
            this.homeAnimals.BackColor = System.Drawing.Color.White;
            this.homeAnimals.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(208)))), ((int)(((byte)(195)))));
            this.homeAnimals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeAnimals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.homeAnimals.Location = new System.Drawing.Point(35, 234);
            this.homeAnimals.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.homeAnimals.Name = "homeAnimals";
            this.homeAnimals.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.homeAnimals.Size = new System.Drawing.Size(440, 68);
            this.homeAnimals.TabIndex = 3;
            this.homeAnimals.Text = "Справочник животных\nКарточки видов и сезоны";
            this.homeAnimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeAnimals.UseVisualStyleBackColor = false;
            // 
            // homeWeapons
            // 
            this.homeWeapons.BackColor = System.Drawing.Color.White;
            this.homeWeapons.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(208)))), ((int)(((byte)(195)))));
            this.homeWeapons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeWeapons.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.homeWeapons.Location = new System.Drawing.Point(35, 314);
            this.homeWeapons.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.homeWeapons.Name = "homeWeapons";
            this.homeWeapons.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.homeWeapons.Size = new System.Drawing.Size(440, 68);
            this.homeWeapons.TabIndex = 4;
            this.homeWeapons.Text = "Справочник оружия\nКарточки моделей и источники";
            this.homeWeapons.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeWeapons.UseVisualStyleBackColor = false;
            // 
            // homeJournal
            // 
            this.homeJournal.BackColor = System.Drawing.Color.White;
            this.homeJournal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(208)))), ((int)(((byte)(195)))));
            this.homeJournal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeJournal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.homeJournal.Location = new System.Drawing.Point(35, 394);
            this.homeJournal.Margin = new System.Windows.Forms.Padding(5, 0, 0, 12);
            this.homeJournal.Name = "homeJournal";
            this.homeJournal.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.homeJournal.Size = new System.Drawing.Size(440, 68);
            this.homeJournal.TabIndex = 5;
            this.homeJournal.Text = "Журнал трофеев\nЗаписи, печать и экспорт";
            this.homeJournal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeJournal.UseVisualStyleBackColor = false;
            // 
            // menu
            // 
            this.menu.AutoScroll = true;
            this.menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(56)))), ((int)(((byte)(35)))));
            this.menu.Controls.Add(this.appHeading);
            this.menu.Controls.Add(this.menuProfile);
            this.menu.Controls.Add(this.menuAnimals);
            this.menu.Controls.Add(this.menuWeapons);
            this.menu.Controls.Add(this.menuJournal);
            this.menu.Controls.Add(this.menuScan);
            this.menu.Controls.Add(this.menuPassword);
            this.menu.Controls.Add(this.menuBackup);
            this.menu.Controls.Add(this.menuLogout);
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Padding = new System.Windows.Forms.Padding(16);
            this.menu.Size = new System.Drawing.Size(245, 620);
            this.menu.TabIndex = 1;
            this.menu.WrapContents = false;
            // 
            // appHeading
            // 
            this.appHeading.AutoSize = true;
            this.appHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.appHeading.ForeColor = System.Drawing.Color.White;
            this.appHeading.Location = new System.Drawing.Point(24, 24);
            this.appHeading.Margin = new System.Windows.Forms.Padding(8, 8, 0, 16);
            this.appHeading.Name = "appHeading";
            this.appHeading.Size = new System.Drawing.Size(183, 82);
            this.appHeading.TabIndex = 0;
            this.appHeading.Text = "Охотничий\nпомощник";
            // 
            // menuProfile
            // 
            this.menuProfile.AutoSize = true;
            this.menuProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuProfile.FlatAppearance.BorderSize = 0;
            this.menuProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuProfile.ForeColor = System.Drawing.Color.White;
            this.menuProfile.Location = new System.Drawing.Point(20, 126);
            this.menuProfile.Margin = new System.Windows.Forms.Padding(4);
            this.menuProfile.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuProfile.Name = "menuProfile";
            this.menuProfile.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuProfile.Size = new System.Drawing.Size(205, 42);
            this.menuProfile.TabIndex = 1;
            this.menuProfile.Text = "Профиль";
            this.menuProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuProfile.UseVisualStyleBackColor = false;
            // 
            // menuAnimals
            // 
            this.menuAnimals.AutoSize = true;
            this.menuAnimals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuAnimals.FlatAppearance.BorderSize = 0;
            this.menuAnimals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuAnimals.ForeColor = System.Drawing.Color.White;
            this.menuAnimals.Location = new System.Drawing.Point(20, 176);
            this.menuAnimals.Margin = new System.Windows.Forms.Padding(4);
            this.menuAnimals.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuAnimals.Name = "menuAnimals";
            this.menuAnimals.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuAnimals.Size = new System.Drawing.Size(239, 42);
            this.menuAnimals.TabIndex = 2;
            this.menuAnimals.Text = "Справочник животных";
            this.menuAnimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuAnimals.UseVisualStyleBackColor = false;
            // 
            // menuWeapons
            // 
            this.menuWeapons.AutoSize = true;
            this.menuWeapons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuWeapons.FlatAppearance.BorderSize = 0;
            this.menuWeapons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuWeapons.ForeColor = System.Drawing.Color.White;
            this.menuWeapons.Location = new System.Drawing.Point(20, 226);
            this.menuWeapons.Margin = new System.Windows.Forms.Padding(4);
            this.menuWeapons.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuWeapons.Name = "menuWeapons";
            this.menuWeapons.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuWeapons.Size = new System.Drawing.Size(218, 42);
            this.menuWeapons.TabIndex = 3;
            this.menuWeapons.Text = "Справочник оружия";
            this.menuWeapons.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuWeapons.UseVisualStyleBackColor = false;
            // 
            // menuJournal
            // 
            this.menuJournal.AutoSize = true;
            this.menuJournal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuJournal.FlatAppearance.BorderSize = 0;
            this.menuJournal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuJournal.ForeColor = System.Drawing.Color.White;
            this.menuJournal.Location = new System.Drawing.Point(20, 276);
            this.menuJournal.Margin = new System.Windows.Forms.Padding(4);
            this.menuJournal.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuJournal.Name = "menuJournal";
            this.menuJournal.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuJournal.Size = new System.Drawing.Size(205, 42);
            this.menuJournal.TabIndex = 4;
            this.menuJournal.Text = "Журнал трофеев";
            this.menuJournal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuJournal.UseVisualStyleBackColor = false;
            // 
            // menuScan
            // 
            this.menuScan.AutoSize = true;
            this.menuScan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuScan.FlatAppearance.BorderSize = 0;
            this.menuScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuScan.ForeColor = System.Drawing.Color.White;
            this.menuScan.Location = new System.Drawing.Point(20, 326);
            this.menuScan.Margin = new System.Windows.Forms.Padding(4);
            this.menuScan.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuScan.Name = "menuScan";
            this.menuScan.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuScan.Size = new System.Drawing.Size(205, 42);
            this.menuScan.TabIndex = 5;
            this.menuScan.Text = "Считать QR-код";
            this.menuScan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuScan.UseVisualStyleBackColor = false;
            // 
            // menuPassword
            // 
            this.menuPassword.AutoSize = true;
            this.menuPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuPassword.FlatAppearance.BorderSize = 0;
            this.menuPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuPassword.ForeColor = System.Drawing.Color.White;
            this.menuPassword.Location = new System.Drawing.Point(20, 376);
            this.menuPassword.Margin = new System.Windows.Forms.Padding(4);
            this.menuPassword.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuPassword.Name = "menuPassword";
            this.menuPassword.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuPassword.Size = new System.Drawing.Size(205, 42);
            this.menuPassword.TabIndex = 6;
            this.menuPassword.Text = "Сменить пароль";
            this.menuPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuPassword.UseVisualStyleBackColor = false;
            // 
            // menuBackup
            // 
            this.menuBackup.AutoSize = true;
            this.menuBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuBackup.FlatAppearance.BorderSize = 0;
            this.menuBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuBackup.ForeColor = System.Drawing.Color.White;
            this.menuBackup.Location = new System.Drawing.Point(20, 426);
            this.menuBackup.Margin = new System.Windows.Forms.Padding(4);
            this.menuBackup.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuBackup.Name = "menuBackup";
            this.menuBackup.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuBackup.Size = new System.Drawing.Size(205, 42);
            this.menuBackup.TabIndex = 7;
            this.menuBackup.Text = "Резервная копия";
            this.menuBackup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuBackup.UseVisualStyleBackColor = false;
            // 
            // menuLogout
            // 
            this.menuLogout.AutoSize = true;
            this.menuLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(75)))), ((int)(((byte)(52)))));
            this.menuLogout.FlatAppearance.BorderSize = 0;
            this.menuLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuLogout.ForeColor = System.Drawing.Color.White;
            this.menuLogout.Location = new System.Drawing.Point(20, 476);
            this.menuLogout.Margin = new System.Windows.Forms.Padding(4);
            this.menuLogout.MinimumSize = new System.Drawing.Size(205, 38);
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Padding = new System.Windows.Forms.Padding(9, 2, 9, 2);
            this.menuLogout.Size = new System.Drawing.Size(205, 42);
            this.menuLogout.TabIndex = 8;
            this.menuLogout.Text = "Выйти из аккаунта";
            this.menuLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menuLogout.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(1212, 620);
            this.Controls.Add(this.workspace);
            this.Controls.Add(this.menu);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.MinimumSize = new System.Drawing.Size(1050, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Охотничий помощник";
            this.workspace.ResumeLayout(false);
            this.columns.ResumeLayout(false);
            this.right.ResumeLayout(false);
            this.roomChat.ResumeLayout(false);
            this.layout.ResumeLayout(false);
            this.connection.ResumeLayout(false);
            this.connection.PerformLayout();
            this.chat.ResumeLayout(false);
            this.chat.PerformLayout();
            this.composer.ResumeLayout(false);
            this.composer.PerformLayout();
            this.home.ResumeLayout(false);
            this.home.PerformLayout();
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
