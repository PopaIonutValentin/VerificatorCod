namespace VerificatorCod.App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            meniuFisier = new ToolStripMenuItem();
            meniuDeschide = new ToolStripMenuItem();
            meniuVerifica = new ToolStripMenuItem();
            meniuSalveazaRaport = new ToolStripMenuItem();
            meniuIesire = new ToolStripMenuItem();
            baraStatus = new StatusStrip();
            etichetaStatusFisier = new ToolStripStatusLabel();
            etichetaStatusLinie = new ToolStripStatusLabel();
            etichetaStatusCaractere = new ToolStripStatusLabel();
            panouActiuni = new Panel();
            butonDemo = new Button();
            butonDeschide = new Button();
            butonVerifica = new Button();
            tabControlPrincipal = new TabControl();
            tabVerificare = new TabPage();
            splitVerificare = new SplitContainer();
            casetaCod = new TextBox();
            panouSpatiuDreapta = new Panel();
            panouRezultate = new Panel();
            tabelProbleme = new DataGridView();
            coloanaTip = new DataGridViewTextBoxColumn();
            coloanaLinie = new DataGridViewTextBoxColumn();
            coloanaMesaj = new DataGridViewTextBoxColumn();
            coloanaRegula = new DataGridViewTextBoxColumn();
            panouAntetRezultate = new Panel();
            etichetaAvertismente = new Label();
            etichetaErori = new Label();
            etichetaTitluRezultate = new Label();
            panouReguli = new Panel();
            tabelReguli = new TableLayoutPanel();
            bifaParanteze = new CheckBox();
            bifaComentarii = new CheckBox();
            bifaEgal = new CheckBox();
            bifaVar = new CheckBox();
            bifaConsoleLog = new CheckBox();
            bifaGhilimele = new CheckBox();
            bifaNode = new CheckBox();
            etichetaTitluReguli = new Label();
            tabIstoric = new TabPage();
            splitIstoric = new SplitContainer();
            panouSpatiuIstoric = new Panel();
            tabelIstoric = new DataGridView();
            coloanaIstoricData = new DataGridViewTextBoxColumn();
            coloanaIstoricErori = new DataGridViewTextBoxColumn();
            coloanaIstoricAvertismente = new DataGridViewTextBoxColumn();
            panouPerioada = new Panel();
            butonSalveazaRaport = new Button();
            dataSfarsit = new DateTimePicker();
            etichetaPanaLa = new Label();
            dataInceput = new DateTimePicker();
            etichetaDeLa = new Label();
            etichetaTitluPerioada = new Label();
            casetaPrevizualizare = new TextBox();
            etichetaTitluPrevizualizare = new Label();
            tabReparare = new TabPage();
            splitReparare = new SplitContainer();
            panouOptiuniReparare = new Panel();
            etichetaRezumat = new Label();
            butonGenereaza = new Button();
            bifaEgalStrict = new CheckBox();
            bifaVarInLet = new CheckBox();
            bifaStergeConsoleLog = new CheckBox();
            bifaStergeComentarii = new CheckBox();
            etichetaTitluReparare = new Label();
            casetaCodReparat = new TextBox();
            butonAplica = new Button();
            etichetaTitluCodReparat = new Label();
            menuStrip1.SuspendLayout();
            baraStatus.SuspendLayout();
            panouActiuni.SuspendLayout();
            tabControlPrincipal.SuspendLayout();
            tabVerificare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitVerificare).BeginInit();
            splitVerificare.Panel1.SuspendLayout();
            splitVerificare.Panel2.SuspendLayout();
            splitVerificare.SuspendLayout();
            panouRezultate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelProbleme).BeginInit();
            panouAntetRezultate.SuspendLayout();
            panouReguli.SuspendLayout();
            tabelReguli.SuspendLayout();
            tabIstoric.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitIstoric).BeginInit();
            splitIstoric.Panel1.SuspendLayout();
            splitIstoric.Panel2.SuspendLayout();
            splitIstoric.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelIstoric).BeginInit();
            panouPerioada.SuspendLayout();
            tabReparare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitReparare).BeginInit();
            splitReparare.Panel1.SuspendLayout();
            splitReparare.Panel2.SuspendLayout();
            splitReparare.SuspendLayout();
            panouOptiuniReparare.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { meniuFisier });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1774, 40);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // meniuFisier
            // 
            meniuFisier.DropDownItems.AddRange(new ToolStripItem[] { meniuDeschide, meniuVerifica, meniuSalveazaRaport, meniuIesire });
            meniuFisier.Name = "meniuFisier";
            meniuFisier.ShortcutKeyDisplayString = "";
            meniuFisier.Size = new Size(89, 36);
            meniuFisier.Text = "Fisier";
            // 
            // meniuDeschide
            // 
            meniuDeschide.Name = "meniuDeschide";
            meniuDeschide.ShortcutKeyDisplayString = "Ctrl+O";
            meniuDeschide.ShortcutKeys = Keys.Control | Keys.O;
            meniuDeschide.Size = new Size(409, 44);
            meniuDeschide.Text = "Deschide fisier.js";
            meniuDeschide.Click += meniuDeschide_Click;
            // 
            // meniuVerifica
            // 
            meniuVerifica.Name = "meniuVerifica";
            meniuVerifica.ShortcutKeyDisplayString = "F5";
            meniuVerifica.ShortcutKeys = Keys.F5;
            meniuVerifica.Size = new Size(409, 44);
            meniuVerifica.Text = "Verifica";
            meniuVerifica.Click += butonVerifica_Click;
            // 
            // meniuSalveazaRaport
            // 
            meniuSalveazaRaport.Name = "meniuSalveazaRaport";
            meniuSalveazaRaport.ShortcutKeyDisplayString = "Ctrl+S";
            meniuSalveazaRaport.ShortcutKeys = Keys.Control | Keys.S;
            meniuSalveazaRaport.Size = new Size(409, 44);
            meniuSalveazaRaport.Text = "Salveaza raport";
            meniuSalveazaRaport.Click += meniuSalveazaRaport_Click;
            // 
            // meniuIesire
            // 
            meniuIesire.Name = "meniuIesire";
            meniuIesire.Size = new Size(409, 44);
            meniuIesire.Text = "Iesire";
            meniuIesire.Click += meniuIesire_Click;
            // 
            // baraStatus
            // 
            baraStatus.ImageScalingSize = new Size(32, 32);
            baraStatus.Items.AddRange(new ToolStripItem[] { etichetaStatusFisier, etichetaStatusLinie, etichetaStatusCaractere });
            baraStatus.Location = new Point(0, 887);
            baraStatus.Name = "baraStatus";
            baraStatus.Padding = new Padding(2, 0, 15, 0);
            baraStatus.Size = new Size(1774, 42);
            baraStatus.SizingGrip = false;
            baraStatus.TabIndex = 16;
            baraStatus.Text = "statusStrip1";
            // 
            // etichetaStatusFisier
            // 
            etichetaStatusFisier.Name = "etichetaStatusFisier";
            etichetaStatusFisier.Size = new Size(1434, 32);
            etichetaStatusFisier.Spring = true;
            etichetaStatusFisier.Text = "Fisier: cod nou";
            etichetaStatusFisier.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // etichetaStatusLinie
            // 
            etichetaStatusLinie.Name = "etichetaStatusLinie";
            etichetaStatusLinie.Size = new Size(83, 32);
            etichetaStatusLinie.Text = "Linia 1";
            // 
            // etichetaStatusCaractere
            // 
            etichetaStatusCaractere.Name = "etichetaStatusCaractere";
            etichetaStatusCaractere.Size = new Size(240, 32);
            etichetaStatusCaractere.Text = "Caractere: 0 / 100000";
            // 
            // panouActiuni
            // 
            panouActiuni.BackColor = Color.White;
            panouActiuni.Controls.Add(butonDemo);
            panouActiuni.Controls.Add(butonDeschide);
            panouActiuni.Controls.Add(butonVerifica);
            panouActiuni.Dock = DockStyle.Top;
            panouActiuni.Location = new Point(0, 40);
            panouActiuni.Margin = new Padding(4, 2, 4, 2);
            panouActiuni.Name = "panouActiuni";
            panouActiuni.Size = new Size(1774, 55);
            panouActiuni.TabIndex = 17;
            // 
            // butonDemo
            // 
            butonDemo.BackColor = Color.WhiteSmoke;
            butonDemo.FlatAppearance.BorderColor = Color.Silver;
            butonDemo.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            butonDemo.FlatStyle = FlatStyle.Flat;
            butonDemo.Location = new Point(219, 9);
            butonDemo.Margin = new Padding(4, 2, 4, 2);
            butonDemo.Name = "butonDemo";
            butonDemo.Size = new Size(201, 41);
            butonDemo.TabIndex = 11;
            butonDemo.Text = "Cod demo";
            butonDemo.UseVisualStyleBackColor = false;
            butonDemo.Click += butonDemo_Click;
            // 
            // butonDeschide
            // 
            butonDeschide.BackColor = Color.WhiteSmoke;
            butonDeschide.FlatAppearance.BorderColor = Color.Silver;
            butonDeschide.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            butonDeschide.FlatStyle = FlatStyle.Flat;
            butonDeschide.Location = new Point(9, 9);
            butonDeschide.Margin = new Padding(4, 2, 4, 2);
            butonDeschide.Name = "butonDeschide";
            butonDeschide.Size = new Size(201, 41);
            butonDeschide.TabIndex = 10;
            butonDeschide.Text = "Deschide .js";
            butonDeschide.UseVisualStyleBackColor = false;
            butonDeschide.Click += meniuDeschide_Click;
            // 
            // butonVerifica
            // 
            butonVerifica.BackColor = Color.RoyalBlue;
            butonVerifica.FlatAppearance.BorderSize = 0;
            butonVerifica.FlatAppearance.MouseOverBackColor = Color.MediumBlue;
            butonVerifica.FlatStyle = FlatStyle.Flat;
            butonVerifica.ForeColor = Color.White;
            butonVerifica.Location = new Point(431, 9);
            butonVerifica.Margin = new Padding(4, 2, 4, 2);
            butonVerifica.Name = "butonVerifica";
            butonVerifica.Size = new Size(201, 41);
            butonVerifica.TabIndex = 9;
            butonVerifica.Text = "Verifica";
            butonVerifica.UseVisualStyleBackColor = false;
            butonVerifica.Click += butonVerifica_Click;
            // 
            // tabControlPrincipal
            // 
            tabControlPrincipal.Controls.Add(tabVerificare);
            tabControlPrincipal.Controls.Add(tabIstoric);
            tabControlPrincipal.Controls.Add(tabReparare);
            tabControlPrincipal.Dock = DockStyle.Fill;
            tabControlPrincipal.Location = new Point(0, 95);
            tabControlPrincipal.Margin = new Padding(4, 2, 4, 2);
            tabControlPrincipal.Name = "tabControlPrincipal";
            tabControlPrincipal.SelectedIndex = 0;
            tabControlPrincipal.Size = new Size(1774, 792);
            tabControlPrincipal.TabIndex = 18;
            // 
            // tabVerificare
            // 
            tabVerificare.BackColor = Color.FromArgb(243, 244, 246);
            tabVerificare.Controls.Add(splitVerificare);
            tabVerificare.Location = new Point(8, 46);
            tabVerificare.Margin = new Padding(4, 2, 4, 2);
            tabVerificare.Name = "tabVerificare";
            tabVerificare.Padding = new Padding(12);
            tabVerificare.Size = new Size(1758, 738);
            tabVerificare.TabIndex = 0;
            tabVerificare.Text = "Verificare";
            // 
            // splitVerificare
            // 
            splitVerificare.Dock = DockStyle.Fill;
            splitVerificare.Location = new Point(12, 12);
            splitVerificare.Margin = new Padding(4, 2, 4, 2);
            splitVerificare.Name = "splitVerificare";
            // 
            // splitVerificare.Panel1
            // 
            splitVerificare.Panel1.Controls.Add(casetaCod);
            splitVerificare.Panel1MinSize = 300;
            // 
            // splitVerificare.Panel2
            // 
            splitVerificare.Panel2.Controls.Add(panouSpatiuDreapta);
            splitVerificare.Panel2.Controls.Add(panouRezultate);
            splitVerificare.Panel2.Controls.Add(panouReguli);
            splitVerificare.Panel2MinSize = 500;
            splitVerificare.Size = new Size(1734, 714);
            splitVerificare.SplitterDistance = 903;
            splitVerificare.SplitterWidth = 12;
            splitVerificare.TabIndex = 0;
            // 
            // casetaCod
            // 
            casetaCod.AcceptsTab = true;
            casetaCod.BorderStyle = BorderStyle.FixedSingle;
            casetaCod.Dock = DockStyle.Fill;
            casetaCod.Font = new Font("Consolas", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            casetaCod.HideSelection = false;
            casetaCod.Location = new Point(0, 0);
            casetaCod.Margin = new Padding(4, 2, 4, 2);
            casetaCod.Multiline = true;
            casetaCod.Name = "casetaCod";
            casetaCod.ScrollBars = ScrollBars.Both;
            casetaCod.Size = new Size(903, 714);
            casetaCod.TabIndex = 2;
            casetaCod.WordWrap = false;
            casetaCod.Click += casetaCod_Click;
            casetaCod.TextChanged += casetaCod_TextChanged;
            casetaCod.KeyUp += casetaCod_KeyUp;
            // 
            // panouSpatiuDreapta
            // 
            panouSpatiuDreapta.Dock = DockStyle.Top;
            panouSpatiuDreapta.Location = new Point(0, 220);
            panouSpatiuDreapta.Name = "panouSpatiuDreapta";
            panouSpatiuDreapta.Size = new Size(819, 12);
            panouSpatiuDreapta.TabIndex = 2;
            // 
            // panouRezultate
            // 
            panouRezultate.BackColor = Color.White;
            panouRezultate.BorderStyle = BorderStyle.FixedSingle;
            panouRezultate.Controls.Add(tabelProbleme);
            panouRezultate.Controls.Add(panouAntetRezultate);
            panouRezultate.Dock = DockStyle.Fill;
            panouRezultate.Location = new Point(0, 220);
            panouRezultate.Margin = new Padding(4, 2, 4, 2);
            panouRezultate.Name = "panouRezultate";
            panouRezultate.Padding = new Padding(9, 11, 9, 11);
            panouRezultate.Size = new Size(819, 494);
            panouRezultate.TabIndex = 1;
            // 
            // tabelProbleme
            // 
            tabelProbleme.AllowUserToAddRows = false;
            tabelProbleme.AllowUserToDeleteRows = false;
            tabelProbleme.AllowUserToResizeRows = false;
            tabelProbleme.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelProbleme.BackgroundColor = Color.White;
            tabelProbleme.BorderStyle = BorderStyle.None;
            tabelProbleme.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabelProbleme.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabelProbleme.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelProbleme.ColumnHeadersHeight = 50;
            tabelProbleme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabelProbleme.Columns.AddRange(new DataGridViewColumn[] { coloanaTip, coloanaLinie, coloanaMesaj, coloanaRegula });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelProbleme.DefaultCellStyle = dataGridViewCellStyle2;
            tabelProbleme.Dock = DockStyle.Fill;
            tabelProbleme.EnableHeadersVisualStyles = false;
            tabelProbleme.GridColor = Color.FromArgb(229, 231, 235);
            tabelProbleme.Location = new Point(9, 60);
            tabelProbleme.Margin = new Padding(4, 2, 4, 2);
            tabelProbleme.Name = "tabelProbleme";
            tabelProbleme.ReadOnly = true;
            tabelProbleme.RowHeadersVisible = false;
            tabelProbleme.RowHeadersWidth = 82;
            tabelProbleme.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelProbleme.Size = new Size(799, 421);
            tabelProbleme.TabIndex = 1;
            tabelProbleme.CellClick += tabelProbleme_CellClick;
            // 
            // coloanaTip
            // 
            coloanaTip.HeaderText = "Tip";
            coloanaTip.MinimumWidth = 10;
            coloanaTip.Name = "coloanaTip";
            coloanaTip.ReadOnly = true;
            // 
            // coloanaLinie
            // 
            coloanaLinie.HeaderText = " Linie";
            coloanaLinie.MinimumWidth = 10;
            coloanaLinie.Name = "coloanaLinie";
            coloanaLinie.ReadOnly = true;
            // 
            // coloanaMesaj
            // 
            coloanaMesaj.HeaderText = "Mesaj";
            coloanaMesaj.MinimumWidth = 10;
            coloanaMesaj.Name = "coloanaMesaj";
            coloanaMesaj.ReadOnly = true;
            // 
            // coloanaRegula
            // 
            coloanaRegula.HeaderText = " Regula";
            coloanaRegula.MinimumWidth = 10;
            coloanaRegula.Name = "coloanaRegula";
            coloanaRegula.ReadOnly = true;
            // 
            // panouAntetRezultate
            // 
            panouAntetRezultate.Controls.Add(etichetaAvertismente);
            panouAntetRezultate.Controls.Add(etichetaErori);
            panouAntetRezultate.Controls.Add(etichetaTitluRezultate);
            panouAntetRezultate.Dock = DockStyle.Top;
            panouAntetRezultate.Location = new Point(9, 11);
            panouAntetRezultate.Margin = new Padding(4, 2, 4, 2);
            panouAntetRezultate.Name = "panouAntetRezultate";
            panouAntetRezultate.Size = new Size(799, 49);
            panouAntetRezultate.TabIndex = 0;
            // 
            // etichetaAvertismente
            // 
            etichetaAvertismente.AutoSize = true;
            etichetaAvertismente.BackColor = Color.LemonChiffon;
            etichetaAvertismente.Dock = DockStyle.Right;
            etichetaAvertismente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaAvertismente.ForeColor = Color.SaddleBrown;
            etichetaAvertismente.Location = new Point(481, 0);
            etichetaAvertismente.Margin = new Padding(4, 0, 4, 0);
            etichetaAvertismente.Name = "etichetaAvertismente";
            etichetaAvertismente.Padding = new Padding(11, 0, 11, 0);
            etichetaAvertismente.Size = new Size(206, 32);
            etichetaAvertismente.TabIndex = 2;
            etichetaAvertismente.Text = "0 avertismente";
            etichetaAvertismente.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // etichetaErori
            // 
            etichetaErori.AutoSize = true;
            etichetaErori.BackColor = Color.MistyRose;
            etichetaErori.Dock = DockStyle.Right;
            etichetaErori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaErori.ForeColor = Color.DarkRed;
            etichetaErori.Location = new Point(687, 0);
            etichetaErori.Margin = new Padding(4, 0, 4, 0);
            etichetaErori.Name = "etichetaErori";
            etichetaErori.Padding = new Padding(11, 0, 11, 0);
            etichetaErori.Size = new Size(112, 32);
            etichetaErori.TabIndex = 1;
            etichetaErori.Text = "0 erori";
            etichetaErori.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // etichetaTitluRezultate
            // 
            etichetaTitluRezultate.AutoSize = true;
            etichetaTitluRezultate.Dock = DockStyle.Left;
            etichetaTitluRezultate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluRezultate.Location = new Point(0, 0);
            etichetaTitluRezultate.Margin = new Padding(4, 0, 4, 0);
            etichetaTitluRezultate.Name = "etichetaTitluRezultate";
            etichetaTitluRezultate.Size = new Size(234, 32);
            etichetaTitluRezultate.TabIndex = 0;
            etichetaTitluRezultate.Text = "Rezultate verificare";
            etichetaTitluRezultate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panouReguli
            // 
            panouReguli.BackColor = Color.White;
            panouReguli.BorderStyle = BorderStyle.FixedSingle;
            panouReguli.Controls.Add(tabelReguli);
            panouReguli.Controls.Add(etichetaTitluReguli);
            panouReguli.Dock = DockStyle.Top;
            panouReguli.Location = new Point(0, 0);
            panouReguli.Margin = new Padding(4, 2, 4, 2);
            panouReguli.Name = "panouReguli";
            panouReguli.Padding = new Padding(9, 11, 9, 11);
            panouReguli.Size = new Size(819, 220);
            panouReguli.TabIndex = 0;
            // 
            // tabelReguli
            // 
            tabelReguli.ColumnCount = 2;
            tabelReguli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabelReguli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabelReguli.Controls.Add(bifaParanteze, 0, 2);
            tabelReguli.Controls.Add(bifaComentarii, 1, 1);
            tabelReguli.Controls.Add(bifaEgal, 0, 1);
            tabelReguli.Controls.Add(bifaVar, 1, 0);
            tabelReguli.Controls.Add(bifaConsoleLog, 0, 0);
            tabelReguli.Controls.Add(bifaGhilimele, 1, 2);
            tabelReguli.Controls.Add(bifaNode, 0, 3);
            tabelReguli.Dock = DockStyle.Fill;
            tabelReguli.Location = new Point(9, 43);
            tabelReguli.Margin = new Padding(4, 2, 4, 2);
            tabelReguli.Name = "tabelReguli";
            tabelReguli.RowCount = 4;
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tabelReguli.Size = new Size(799, 164);
            tabelReguli.TabIndex = 1;
            // 
            // bifaParanteze
            // 
            bifaParanteze.AutoSize = true;
            bifaParanteze.Checked = true;
            bifaParanteze.CheckState = CheckState.Checked;
            bifaParanteze.Location = new Point(4, 84);
            bifaParanteze.Margin = new Padding(4, 2, 4, 2);
            bifaParanteze.Name = "bifaParanteze";
            bifaParanteze.Size = new Size(151, 36);
            bifaParanteze.TabIndex = 8;
            bifaParanteze.Text = "paranteze";
            bifaParanteze.UseVisualStyleBackColor = true;
            // 
            // bifaComentarii
            // 
            bifaComentarii.AutoSize = true;
            bifaComentarii.Checked = true;
            bifaComentarii.CheckState = CheckState.Checked;
            bifaComentarii.Location = new Point(403, 43);
            bifaComentarii.Margin = new Padding(4, 2, 4, 2);
            bifaComentarii.Name = "bifaComentarii";
            bifaComentarii.Size = new Size(267, 36);
            bifaComentarii.TabIndex = 6;
            bifaComentarii.Text = "comentarii neinchise";
            bifaComentarii.UseVisualStyleBackColor = true;
            // 
            // bifaEgal
            // 
            bifaEgal.AutoSize = true;
            bifaEgal.Checked = true;
            bifaEgal.CheckState = CheckState.Checked;
            bifaEgal.Location = new Point(4, 43);
            bifaEgal.Margin = new Padding(4, 2, 4, 2);
            bifaEgal.Name = "bifaEgal";
            bifaEgal.Size = new Size(232, 36);
            bifaEgal.TabIndex = 5;
            bifaEgal.Text = "== in loc de ===";
            bifaEgal.UseVisualStyleBackColor = true;
            // 
            // bifaVar
            // 
            bifaVar.AutoSize = true;
            bifaVar.Checked = true;
            bifaVar.CheckState = CheckState.Checked;
            bifaVar.Location = new Point(403, 2);
            bifaVar.Margin = new Padding(4, 2, 4, 2);
            bifaVar.Name = "bifaVar";
            bifaVar.RightToLeft = RightToLeft.No;
            bifaVar.Size = new Size(277, 36);
            bifaVar.TabIndex = 4;
            bifaVar.Text = "var in loc de let/const";
            bifaVar.UseVisualStyleBackColor = true;
            // 
            // bifaConsoleLog
            // 
            bifaConsoleLog.AutoSize = true;
            bifaConsoleLog.Checked = true;
            bifaConsoleLog.CheckState = CheckState.Checked;
            bifaConsoleLog.Location = new Point(4, 2);
            bifaConsoleLog.Margin = new Padding(4, 2, 4, 2);
            bifaConsoleLog.Name = "bifaConsoleLog";
            bifaConsoleLog.Size = new Size(222, 36);
            bifaConsoleLog.TabIndex = 3;
            bifaConsoleLog.Text = "console.log uitat";
            bifaConsoleLog.UseVisualStyleBackColor = true;
            // 
            // bifaGhilimele
            // 
            bifaGhilimele.AutoSize = true;
            bifaGhilimele.Checked = true;
            bifaGhilimele.CheckState = CheckState.Checked;
            bifaGhilimele.Location = new Point(403, 84);
            bifaGhilimele.Margin = new Padding(4, 2, 4, 2);
            bifaGhilimele.Name = "bifaGhilimele";
            bifaGhilimele.Size = new Size(253, 36);
            bifaGhilimele.TabIndex = 9;
            bifaGhilimele.Text = "ghilimele neinchise";
            bifaGhilimele.UseVisualStyleBackColor = true;
            // 
            // bifaNode
            // 
            bifaNode.AutoSize = true;
            bifaNode.Location = new Point(4, 125);
            bifaNode.Margin = new Padding(4, 2, 4, 2);
            bifaNode.Name = "bifaNode";
            bifaNode.Size = new Size(220, 36);
            bifaNode.TabIndex = 10;
            bifaNode.Text = "sintaxa (Node.js)";
            bifaNode.UseVisualStyleBackColor = true;
            // 
            // etichetaTitluReguli
            // 
            etichetaTitluReguli.AutoSize = true;
            etichetaTitluReguli.Dock = DockStyle.Top;
            etichetaTitluReguli.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluReguli.Location = new Point(9, 11);
            etichetaTitluReguli.Margin = new Padding(4, 0, 4, 0);
            etichetaTitluReguli.Name = "etichetaTitluReguli";
            etichetaTitluReguli.Size = new Size(235, 32);
            etichetaTitluReguli.TabIndex = 0;
            etichetaTitluReguli.Text = "Reguli de verificare";
            // 
            // tabIstoric
            // 
            tabIstoric.BackColor = Color.FromArgb(243, 244, 246);
            tabIstoric.Controls.Add(splitIstoric);
            tabIstoric.Location = new Point(8, 46);
            tabIstoric.Margin = new Padding(4, 2, 4, 2);
            tabIstoric.Name = "tabIstoric";
            tabIstoric.Padding = new Padding(12);
            tabIstoric.Size = new Size(1758, 738);
            tabIstoric.TabIndex = 1;
            tabIstoric.Text = "Istoric si raport";
            // 
            // splitIstoric
            // 
            splitIstoric.Dock = DockStyle.Fill;
            splitIstoric.Location = new Point(12, 12);
            splitIstoric.Margin = new Padding(4, 2, 4, 2);
            splitIstoric.Name = "splitIstoric";
            // 
            // splitIstoric.Panel1
            // 
            splitIstoric.Panel1.Controls.Add(panouSpatiuIstoric);
            splitIstoric.Panel1.Controls.Add(tabelIstoric);
            splitIstoric.Panel1.Controls.Add(panouPerioada);
            splitIstoric.Panel1MinSize = 400;
            // 
            // splitIstoric.Panel2
            // 
            splitIstoric.Panel2.Controls.Add(casetaPrevizualizare);
            splitIstoric.Panel2.Controls.Add(etichetaTitluPrevizualizare);
            splitIstoric.Panel2MinSize = 400;
            splitIstoric.Size = new Size(1734, 714);
            splitIstoric.SplitterDistance = 808;
            splitIstoric.SplitterWidth = 12;
            splitIstoric.TabIndex = 0;
            // 
            // panouSpatiuIstoric
            // 
            panouSpatiuIstoric.Dock = DockStyle.Top;
            panouSpatiuIstoric.Location = new Point(0, 209);
            panouSpatiuIstoric.Name = "panouSpatiuIstoric";
            panouSpatiuIstoric.Size = new Size(808, 12);
            panouSpatiuIstoric.TabIndex = 2;
            // 
            // tabelIstoric
            // 
            tabelIstoric.AllowUserToAddRows = false;
            tabelIstoric.AllowUserToDeleteRows = false;
            tabelIstoric.AllowUserToResizeRows = false;
            tabelIstoric.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelIstoric.BackgroundColor = Color.White;
            tabelIstoric.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabelIstoric.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            tabelIstoric.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            tabelIstoric.ColumnHeadersHeight = 50;
            tabelIstoric.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabelIstoric.Columns.AddRange(new DataGridViewColumn[] { coloanaIstoricData, coloanaIstoricErori, coloanaIstoricAvertismente });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            tabelIstoric.DefaultCellStyle = dataGridViewCellStyle4;
            tabelIstoric.Dock = DockStyle.Fill;
            tabelIstoric.EnableHeadersVisualStyles = false;
            tabelIstoric.GridColor = Color.FromArgb(229, 231, 235);
            tabelIstoric.Location = new Point(0, 209);
            tabelIstoric.Margin = new Padding(4, 2, 4, 2);
            tabelIstoric.Name = "tabelIstoric";
            tabelIstoric.ReadOnly = true;
            tabelIstoric.RowHeadersVisible = false;
            tabelIstoric.RowHeadersWidth = 82;
            tabelIstoric.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelIstoric.Size = new Size(808, 505);
            tabelIstoric.TabIndex = 1;
            // 
            // coloanaIstoricData
            // 
            coloanaIstoricData.FillWeight = 200F;
            coloanaIstoricData.HeaderText = "Data";
            coloanaIstoricData.MinimumWidth = 10;
            coloanaIstoricData.Name = "coloanaIstoricData";
            coloanaIstoricData.ReadOnly = true;
            // 
            // coloanaIstoricErori
            // 
            coloanaIstoricErori.HeaderText = "Erori";
            coloanaIstoricErori.MinimumWidth = 10;
            coloanaIstoricErori.Name = "coloanaIstoricErori";
            coloanaIstoricErori.ReadOnly = true;
            // 
            // coloanaIstoricAvertismente
            // 
            coloanaIstoricAvertismente.HeaderText = "Avertismente";
            coloanaIstoricAvertismente.MinimumWidth = 10;
            coloanaIstoricAvertismente.Name = "coloanaIstoricAvertismente";
            coloanaIstoricAvertismente.ReadOnly = true;
            // 
            // panouPerioada
            // 
            panouPerioada.BackColor = Color.White;
            panouPerioada.BorderStyle = BorderStyle.FixedSingle;
            panouPerioada.Controls.Add(butonSalveazaRaport);
            panouPerioada.Controls.Add(dataSfarsit);
            panouPerioada.Controls.Add(etichetaPanaLa);
            panouPerioada.Controls.Add(dataInceput);
            panouPerioada.Controls.Add(etichetaDeLa);
            panouPerioada.Controls.Add(etichetaTitluPerioada);
            panouPerioada.Dock = DockStyle.Top;
            panouPerioada.Location = new Point(0, 0);
            panouPerioada.Margin = new Padding(4, 2, 4, 2);
            panouPerioada.Name = "panouPerioada";
            panouPerioada.Padding = new Padding(9, 11, 9, 11);
            panouPerioada.Size = new Size(808, 209);
            panouPerioada.TabIndex = 0;
            // 
            // butonSalveazaRaport
            // 
            butonSalveazaRaport.BackColor = Color.RoyalBlue;
            butonSalveazaRaport.FlatAppearance.BorderSize = 0;
            butonSalveazaRaport.FlatStyle = FlatStyle.Flat;
            butonSalveazaRaport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            butonSalveazaRaport.ForeColor = Color.White;
            butonSalveazaRaport.Location = new Point(15, 145);
            butonSalveazaRaport.Margin = new Padding(4, 2, 4, 2);
            butonSalveazaRaport.Name = "butonSalveazaRaport";
            butonSalveazaRaport.Size = new Size(626, 45);
            butonSalveazaRaport.TabIndex = 1;
            butonSalveazaRaport.Text = "Salveaza raport (.txt)";
            butonSalveazaRaport.UseVisualStyleBackColor = false;
            butonSalveazaRaport.Click += meniuSalveazaRaport_Click;
            // 
            // dataSfarsit
            // 
            dataSfarsit.Format = DateTimePickerFormat.Short;
            dataSfarsit.Location = new Point(340, 90);
            dataSfarsit.Margin = new Padding(4, 2, 4, 2);
            dataSfarsit.Name = "dataSfarsit";
            dataSfarsit.Size = new Size(299, 39);
            dataSfarsit.TabIndex = 18;
            dataSfarsit.ValueChanged += PerioadaSchimbata;
            // 
            // etichetaPanaLa
            // 
            etichetaPanaLa.AutoSize = true;
            etichetaPanaLa.Location = new Point(340, 55);
            etichetaPanaLa.Margin = new Padding(4, 0, 4, 0);
            etichetaPanaLa.Name = "etichetaPanaLa";
            etichetaPanaLa.Size = new Size(94, 32);
            etichetaPanaLa.TabIndex = 17;
            etichetaPanaLa.Text = "Pana la:";
            // 
            // dataInceput
            // 
            dataInceput.Format = DateTimePickerFormat.Short;
            dataInceput.Location = new Point(15, 90);
            dataInceput.Margin = new Padding(4, 2, 4, 2);
            dataInceput.Name = "dataInceput";
            dataInceput.Size = new Size(299, 39);
            dataInceput.TabIndex = 16;
            dataInceput.ValueChanged += PerioadaSchimbata;
            // 
            // etichetaDeLa
            // 
            etichetaDeLa.AutoSize = true;
            etichetaDeLa.Location = new Point(15, 55);
            etichetaDeLa.Margin = new Padding(4, 0, 4, 0);
            etichetaDeLa.Name = "etichetaDeLa";
            etichetaDeLa.Size = new Size(74, 32);
            etichetaDeLa.TabIndex = 15;
            etichetaDeLa.Text = "De la:";
            // 
            // etichetaTitluPerioada
            // 
            etichetaTitluPerioada.AutoSize = true;
            etichetaTitluPerioada.Dock = DockStyle.Top;
            etichetaTitluPerioada.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluPerioada.Location = new Point(9, 11);
            etichetaTitluPerioada.Margin = new Padding(4, 0, 4, 0);
            etichetaTitluPerioada.Name = "etichetaTitluPerioada";
            etichetaTitluPerioada.Size = new Size(341, 32);
            etichetaTitluPerioada.TabIndex = 0;
            etichetaTitluPerioada.Text = "Generare raport pe perioada";
            // 
            // casetaPrevizualizare
            // 
            casetaPrevizualizare.BackColor = Color.White;
            casetaPrevizualizare.Dock = DockStyle.Fill;
            casetaPrevizualizare.Font = new Font("Consolas", 9F);
            casetaPrevizualizare.Location = new Point(0, 32);
            casetaPrevizualizare.Margin = new Padding(4, 2, 4, 2);
            casetaPrevizualizare.Multiline = true;
            casetaPrevizualizare.Name = "casetaPrevizualizare";
            casetaPrevizualizare.ReadOnly = true;
            casetaPrevizualizare.ScrollBars = ScrollBars.Vertical;
            casetaPrevizualizare.Size = new Size(914, 682);
            casetaPrevizualizare.TabIndex = 1;
            // 
            // etichetaTitluPrevizualizare
            // 
            etichetaTitluPrevizualizare.AutoSize = true;
            etichetaTitluPrevizualizare.Dock = DockStyle.Top;
            etichetaTitluPrevizualizare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluPrevizualizare.Location = new Point(0, 0);
            etichetaTitluPrevizualizare.Margin = new Padding(4, 0, 4, 0);
            etichetaTitluPrevizualizare.Name = "etichetaTitluPrevizualizare";
            etichetaTitluPrevizualizare.Size = new Size(254, 32);
            etichetaTitluPrevizualizare.TabIndex = 0;
            etichetaTitluPrevizualizare.Text = "Previzualizare raport";
            // 
            // tabReparare
            // 
            tabReparare.BackColor = Color.FromArgb(243, 244, 246);
            tabReparare.Controls.Add(splitReparare);
            tabReparare.Location = new Point(8, 46);
            tabReparare.Name = "tabReparare";
            tabReparare.Padding = new Padding(12);
            tabReparare.Size = new Size(1758, 738);
            tabReparare.TabIndex = 2;
            tabReparare.Text = "Reparare";
            // 
            // splitReparare
            // 
            splitReparare.Dock = DockStyle.Fill;
            splitReparare.Location = new Point(12, 12);
            splitReparare.Name = "splitReparare";
            // 
            // splitReparare.Panel1
            // 
            splitReparare.Panel1.Controls.Add(panouOptiuniReparare);
            // 
            // splitReparare.Panel2
            // 
            splitReparare.Panel2.Controls.Add(casetaCodReparat);
            splitReparare.Panel2.Controls.Add(butonAplica);
            splitReparare.Panel2.Controls.Add(etichetaTitluCodReparat);
            splitReparare.Size = new Size(1734, 714);
            splitReparare.SplitterDistance = 808;
            splitReparare.SplitterWidth = 12;
            splitReparare.TabIndex = 0;
            // 
            // panouOptiuniReparare
            // 
            panouOptiuniReparare.BackColor = Color.White;
            panouOptiuniReparare.BorderStyle = BorderStyle.FixedSingle;
            panouOptiuniReparare.Controls.Add(etichetaRezumat);
            panouOptiuniReparare.Controls.Add(butonGenereaza);
            panouOptiuniReparare.Controls.Add(bifaEgalStrict);
            panouOptiuniReparare.Controls.Add(bifaVarInLet);
            panouOptiuniReparare.Controls.Add(bifaStergeConsoleLog);
            panouOptiuniReparare.Controls.Add(bifaStergeComentarii);
            panouOptiuniReparare.Controls.Add(etichetaTitluReparare);
            panouOptiuniReparare.Dock = DockStyle.Top;
            panouOptiuniReparare.Location = new Point(0, 0);
            panouOptiuniReparare.Name = "panouOptiuniReparare";
            panouOptiuniReparare.Padding = new Padding(9, 11, 9, 11);
            panouOptiuniReparare.Size = new Size(808, 420);
            panouOptiuniReparare.TabIndex = 0;
            // 
            // etichetaRezumat
            // 
            etichetaRezumat.Location = new Point(12, 305);
            etichetaRezumat.Name = "etichetaRezumat";
            etichetaRezumat.Size = new Size(760, 110);
            etichetaRezumat.TabIndex = 6;
            // 
            // butonGenereaza
            // 
            butonGenereaza.BackColor = Color.RoyalBlue;
            butonGenereaza.FlatAppearance.BorderSize = 0;
            butonGenereaza.FlatStyle = FlatStyle.Flat;
            butonGenereaza.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            butonGenereaza.ForeColor = Color.White;
            butonGenereaza.Location = new Point(12, 245);
            butonGenereaza.Name = "butonGenereaza";
            butonGenereaza.Size = new Size(300, 45);
            butonGenereaza.TabIndex = 5;
            butonGenereaza.Text = "Genereaza";
            butonGenereaza.UseVisualStyleBackColor = false;
            butonGenereaza.Click += butonGenereaza_Click;
            // 
            // bifaEgalStrict
            // 
            bifaEgalStrict.AutoSize = true;
            bifaEgalStrict.Location = new Point(12, 186);
            bifaEgalStrict.Name = "bifaEgalStrict";
            bifaEgalStrict.Size = new Size(312, 36);
            bifaEgalStrict.TabIndex = 4;
            bifaEgalStrict.Text = "== -> ===  si  != -> !==";
            bifaEgalStrict.UseVisualStyleBackColor = true;
            // 
            // bifaVarInLet
            // 
            bifaVarInLet.AutoSize = true;
            bifaVarInLet.Checked = true;
            bifaVarInLet.CheckState = CheckState.Checked;
            bifaVarInLet.Location = new Point(12, 144);
            bifaVarInLet.Name = "bifaVarInLet";
            bifaVarInLet.Size = new Size(145, 36);
            bifaVarInLet.TabIndex = 3;
            bifaVarInLet.Text = "var -> let";
            bifaVarInLet.UseVisualStyleBackColor = true;
            // 
            // bifaStergeConsoleLog
            // 
            bifaStergeConsoleLog.AutoSize = true;
            bifaStergeConsoleLog.Checked = true;
            bifaStergeConsoleLog.CheckState = CheckState.Checked;
            bifaStergeConsoleLog.Location = new Point(12, 102);
            bifaStergeConsoleLog.Name = "bifaStergeConsoleLog";
            bifaStergeConsoleLog.Size = new Size(242, 36);
            bifaStergeConsoleLog.TabIndex = 2;
            bifaStergeConsoleLog.Text = "Sterge console.log";
            bifaStergeConsoleLog.UseVisualStyleBackColor = true;
            // 
            // bifaStergeComentarii
            // 
            bifaStergeComentarii.AutoSize = true;
            bifaStergeComentarii.Checked = true;
            bifaStergeComentarii.CheckState = CheckState.Checked;
            bifaStergeComentarii.Location = new Point(12, 60);
            bifaStergeComentarii.Name = "bifaStergeComentarii";
            bifaStergeComentarii.Size = new Size(253, 36);
            bifaStergeComentarii.TabIndex = 1;
            bifaStergeComentarii.Text = "Sterge comentariile";
            bifaStergeComentarii.UseVisualStyleBackColor = true;
            // 
            // etichetaTitluReparare
            // 
            etichetaTitluReparare.AutoSize = true;
            etichetaTitluReparare.Dock = DockStyle.Top;
            etichetaTitluReparare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluReparare.Location = new Point(9, 11);
            etichetaTitluReparare.Name = "etichetaTitluReparare";
            etichetaTitluReparare.Size = new Size(154, 32);
            etichetaTitluReparare.TabIndex = 0;
            etichetaTitluReparare.Text = "Ce sa repare";
            // 
            // casetaCodReparat
            // 
            casetaCodReparat.BackColor = Color.White;
            casetaCodReparat.Dock = DockStyle.Fill;
            casetaCodReparat.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            casetaCodReparat.Location = new Point(0, 32);
            casetaCodReparat.Multiline = true;
            casetaCodReparat.Name = "casetaCodReparat";
            casetaCodReparat.ReadOnly = true;
            casetaCodReparat.ScrollBars = ScrollBars.Both;
            casetaCodReparat.Size = new Size(914, 637);
            casetaCodReparat.TabIndex = 2;
            casetaCodReparat.WordWrap = false;
            // 
            // butonAplica
            // 
            butonAplica.BackColor = Color.RoyalBlue;
            butonAplica.Dock = DockStyle.Bottom;
            butonAplica.FlatAppearance.BorderSize = 0;
            butonAplica.FlatStyle = FlatStyle.Flat;
            butonAplica.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            butonAplica.ForeColor = Color.White;
            butonAplica.Location = new Point(0, 669);
            butonAplica.Name = "butonAplica";
            butonAplica.Size = new Size(914, 45);
            butonAplica.TabIndex = 1;
            butonAplica.Text = "Aplica in editor";
            butonAplica.UseVisualStyleBackColor = false;
            butonAplica.Click += butonAplica_Click;
            // 
            // etichetaTitluCodReparat
            // 
            etichetaTitluCodReparat.AutoSize = true;
            etichetaTitluCodReparat.Dock = DockStyle.Top;
            etichetaTitluCodReparat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluCodReparat.Location = new Point(0, 0);
            etichetaTitluCodReparat.Name = "etichetaTitluCodReparat";
            etichetaTitluCodReparat.Size = new Size(334, 32);
            etichetaTitluCodReparat.TabIndex = 0;
            etichetaTitluCodReparat.Text = "Cod reparat (previzualizare)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1774, 929);
            Controls.Add(tabControlPrincipal);
            Controls.Add(panouActiuni);
            Controls.Add(baraStatus);
            Controls.Add(menuStrip1);
            HelpButton = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 2, 4, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Verificator cod JavaScript";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            baraStatus.ResumeLayout(false);
            baraStatus.PerformLayout();
            panouActiuni.ResumeLayout(false);
            tabControlPrincipal.ResumeLayout(false);
            tabVerificare.ResumeLayout(false);
            splitVerificare.Panel1.ResumeLayout(false);
            splitVerificare.Panel1.PerformLayout();
            splitVerificare.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitVerificare).EndInit();
            splitVerificare.ResumeLayout(false);
            panouRezultate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelProbleme).EndInit();
            panouAntetRezultate.ResumeLayout(false);
            panouAntetRezultate.PerformLayout();
            panouReguli.ResumeLayout(false);
            panouReguli.PerformLayout();
            tabelReguli.ResumeLayout(false);
            tabelReguli.PerformLayout();
            tabIstoric.ResumeLayout(false);
            splitIstoric.Panel1.ResumeLayout(false);
            splitIstoric.Panel2.ResumeLayout(false);
            splitIstoric.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitIstoric).EndInit();
            splitIstoric.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelIstoric).EndInit();
            panouPerioada.ResumeLayout(false);
            panouPerioada.PerformLayout();
            tabReparare.ResumeLayout(false);
            splitReparare.Panel1.ResumeLayout(false);
            splitReparare.Panel2.ResumeLayout(false);
            splitReparare.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitReparare).EndInit();
            splitReparare.ResumeLayout(false);
            panouOptiuniReparare.ResumeLayout(false);
            panouOptiuniReparare.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem meniuFisier;
        private ToolStripMenuItem meniuDeschide;
        private ToolStripMenuItem meniuSalveazaRaport;
        private ToolStripMenuItem meniuIesire;
        private StatusStrip baraStatus;
        private ToolStripStatusLabel etichetaStatusFisier;
        private ToolStripStatusLabel etichetaStatusLinie;
        private ToolStripStatusLabel etichetaStatusCaractere;
        private Panel panouActiuni;
        private TabControl tabControlPrincipal;
        private TabPage tabVerificare;
        private TabPage tabIstoric;
        private SplitContainer splitVerificare;
        private TextBox casetaCod;
        private Panel panouReguli;
        private TableLayoutPanel tabelReguli;
        private Label etichetaTitluReguli;
        private CheckBox bifaParanteze;
        private CheckBox bifaComentarii;
        private CheckBox bifaEgal;
        private CheckBox bifaVar;
        private CheckBox bifaConsoleLog;
        private CheckBox bifaGhilimele;
        private Panel panouRezultate;
        private Panel panouAntetRezultate;
        private Label etichetaAvertismente;
        private Label etichetaErori;
        private Label etichetaTitluRezultate;
        private DataGridView tabelProbleme;
        private DataGridViewTextBoxColumn coloanaTip;
        private DataGridViewTextBoxColumn coloanaLinie;
        private DataGridViewTextBoxColumn coloanaMesaj;
        private DataGridViewTextBoxColumn coloanaRegula;
        private Button butonVerifica;
        private SplitContainer splitIstoric;
        private Panel panouPerioada;
        private Label etichetaDeLa;
        private Label etichetaTitluPerioada;
        private DateTimePicker dataSfarsit;
        private Label etichetaPanaLa;
        private DateTimePicker dataInceput;
        private Button butonSalveazaRaport;
        private DataGridView tabelIstoric;
        private DataGridViewTextBoxColumn coloanaIstoricData;
        private DataGridViewTextBoxColumn coloanaIstoricErori;
        private DataGridViewTextBoxColumn coloanaIstoricAvertismente;
        private TextBox casetaPrevizualizare;
        private Label etichetaTitluPrevizualizare;
        private Button butonDeschide;
        private Button butonDemo;
        private ToolStripMenuItem meniuVerifica;
        private Panel panouSpatiuDreapta;
        private Panel panouSpatiuIstoric;
        private CheckBox bifaNode;
        private TabPage tabReparare;
        private SplitContainer splitReparare;
        private Panel panouOptiuniReparare;
        private CheckBox bifaEgalStrict;
        private CheckBox bifaVarInLet;
        private CheckBox bifaStergeConsoleLog;
        private CheckBox bifaStergeComentarii;
        private Label etichetaTitluReparare;
        private Label etichetaRezumat;
        private Button butonGenereaza;
        private Label etichetaTitluCodReparat;
        private TextBox casetaCodReparat;
        private Button butonAplica;
    }
}