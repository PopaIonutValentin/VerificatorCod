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
            menuStrip1 = new MenuStrip();
            meniuFisier = new ToolStripMenuItem();
            meniuDeschide = new ToolStripMenuItem();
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
            etichetaTitluReguli = new Label();
            tabIstoric = new TabPage();
            splitIstoric = new SplitContainer();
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
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { meniuFisier });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1871, 40);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // meniuFisier
            // 
            meniuFisier.DropDownItems.AddRange(new ToolStripItem[] { meniuDeschide, meniuSalveazaRaport, meniuIesire });
            meniuFisier.Name = "meniuFisier";
            meniuFisier.Size = new Size(89, 36);
            meniuFisier.Text = "Fisier";
            // 
            // meniuDeschide
            // 
            meniuDeschide.Name = "meniuDeschide";
            meniuDeschide.Size = new Size(324, 44);
            meniuDeschide.Text = "Deschide fisier.js";
            meniuDeschide.Click += meniuDeschide_Click;
            // 
            // meniuSalveazaRaport
            // 
            meniuSalveazaRaport.Name = "meniuSalveazaRaport";
            meniuSalveazaRaport.Size = new Size(324, 44);
            meniuSalveazaRaport.Text = "Salveaza raport";
            meniuSalveazaRaport.Click += meniuSalveazaRaport_Click;
            // 
            // meniuIesire
            // 
            meniuIesire.Name = "meniuIesire";
            meniuIesire.Size = new Size(324, 44);
            meniuIesire.Text = "Iesire";
            meniuIesire.Click += meniuIesire_Click;
            // 
            // baraStatus
            // 
            baraStatus.ImageScalingSize = new Size(32, 32);
            baraStatus.Items.AddRange(new ToolStripItem[] { etichetaStatusFisier, etichetaStatusLinie, etichetaStatusCaractere });
            baraStatus.Location = new Point(0, 926);
            baraStatus.Name = "baraStatus";
            baraStatus.Size = new Size(1871, 42);
            baraStatus.TabIndex = 16;
            baraStatus.Text = "statusStrip1";
            // 
            // etichetaStatusFisier
            // 
            etichetaStatusFisier.Name = "etichetaStatusFisier";
            etichetaStatusFisier.Size = new Size(169, 32);
            etichetaStatusFisier.Text = "Fisier: cod nou";
            // 
            // etichetaStatusLinie
            // 
            etichetaStatusLinie.Name = "etichetaStatusLinie";
            etichetaStatusLinie.Size = new Size(1447, 32);
            etichetaStatusLinie.Spring = true;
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
            panouActiuni.Name = "panouActiuni";
            panouActiuni.Size = new Size(1871, 56);
            panouActiuni.TabIndex = 17;
            // 
            // butonDemo
            // 
            butonDemo.BackColor = Color.WhiteSmoke;
            butonDemo.FlatAppearance.BorderColor = Color.Silver;
            butonDemo.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            butonDemo.FlatStyle = FlatStyle.Flat;
            butonDemo.Location = new Point(220, 8);
            butonDemo.Name = "butonDemo";
            butonDemo.Size = new Size(200, 40);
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
            butonDeschide.Location = new Point(10, 8);
            butonDeschide.Name = "butonDeschide";
            butonDeschide.Size = new Size(200, 40);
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
            butonVerifica.Location = new Point(430, 8);
            butonVerifica.Name = "butonVerifica";
            butonVerifica.Size = new Size(200, 40);
            butonVerifica.TabIndex = 9;
            butonVerifica.Text = "Verifica";
            butonVerifica.UseVisualStyleBackColor = false;
            butonVerifica.Click += butonVerifica_Click;
            // 
            // tabControlPrincipal
            // 
            tabControlPrincipal.Controls.Add(tabVerificare);
            tabControlPrincipal.Controls.Add(tabIstoric);
            tabControlPrincipal.Dock = DockStyle.Fill;
            tabControlPrincipal.Location = new Point(0, 96);
            tabControlPrincipal.Name = "tabControlPrincipal";
            tabControlPrincipal.SelectedIndex = 0;
            tabControlPrincipal.Size = new Size(1871, 830);
            tabControlPrincipal.TabIndex = 18;
            // 
            // tabVerificare
            // 
            tabVerificare.Controls.Add(splitVerificare);
            tabVerificare.Location = new Point(8, 46);
            tabVerificare.Name = "tabVerificare";
            tabVerificare.Padding = new Padding(3);
            tabVerificare.Size = new Size(1855, 776);
            tabVerificare.TabIndex = 0;
            tabVerificare.Text = "Verificare";
            tabVerificare.UseVisualStyleBackColor = true;
            // 
            // splitVerificare
            // 
            splitVerificare.Dock = DockStyle.Fill;
            splitVerificare.Location = new Point(3, 3);
            splitVerificare.Name = "splitVerificare";
            // 
            // splitVerificare.Panel1
            // 
            splitVerificare.Panel1.Controls.Add(casetaCod);
            // 
            // splitVerificare.Panel2
            // 
            splitVerificare.Panel2.Controls.Add(panouRezultate);
            splitVerificare.Panel2.Controls.Add(panouReguli);
            splitVerificare.Size = new Size(1849, 770);
            splitVerificare.SplitterDistance = 616;
            splitVerificare.TabIndex = 0;
            // 
            // casetaCod
            // 
            casetaCod.AcceptsTab = true;
            casetaCod.Dock = DockStyle.Fill;
            casetaCod.Font = new Font("Consolas", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            casetaCod.Location = new Point(0, 0);
            casetaCod.Multiline = true;
            casetaCod.Name = "casetaCod";
            casetaCod.ScrollBars = ScrollBars.Both;
            casetaCod.Size = new Size(616, 770);
            casetaCod.TabIndex = 2;
            casetaCod.WordWrap = false;
            // 
            // panouRezultate
            // 
            panouRezultate.BackColor = Color.White;
            panouRezultate.Controls.Add(tabelProbleme);
            panouRezultate.Controls.Add(panouAntetRezultate);
            panouRezultate.Dock = DockStyle.Fill;
            panouRezultate.Location = new Point(0, 180);
            panouRezultate.Name = "panouRezultate";
            panouRezultate.Padding = new Padding(10);
            panouRezultate.Size = new Size(1229, 590);
            panouRezultate.TabIndex = 1;
            // 
            // tabelProbleme
            // 
            tabelProbleme.AllowUserToAddRows = false;
            tabelProbleme.AllowUserToDeleteRows = false;
            tabelProbleme.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelProbleme.BackgroundColor = Color.White;
            tabelProbleme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabelProbleme.Columns.AddRange(new DataGridViewColumn[] { coloanaTip, coloanaLinie, coloanaMesaj, coloanaRegula });
            tabelProbleme.Dock = DockStyle.Fill;
            tabelProbleme.Location = new Point(10, 60);
            tabelProbleme.Name = "tabelProbleme";
            tabelProbleme.ReadOnly = true;
            tabelProbleme.RowHeadersVisible = false;
            tabelProbleme.RowHeadersWidth = 82;
            tabelProbleme.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelProbleme.Size = new Size(1209, 520);
            tabelProbleme.TabIndex = 1;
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
            panouAntetRezultate.Location = new Point(10, 10);
            panouAntetRezultate.Name = "panouAntetRezultate";
            panouAntetRezultate.Size = new Size(1209, 50);
            panouAntetRezultate.TabIndex = 0;
            // 
            // etichetaAvertismente
            // 
            etichetaAvertismente.AutoSize = true;
            etichetaAvertismente.BackColor = Color.LemonChiffon;
            etichetaAvertismente.Dock = DockStyle.Right;
            etichetaAvertismente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaAvertismente.ForeColor = Color.SaddleBrown;
            etichetaAvertismente.Location = new Point(887, 0);
            etichetaAvertismente.Name = "etichetaAvertismente";
            etichetaAvertismente.Padding = new Padding(12, 0, 12, 0);
            etichetaAvertismente.Size = new Size(208, 32);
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
            etichetaErori.Location = new Point(1095, 0);
            etichetaErori.Name = "etichetaErori";
            etichetaErori.Padding = new Padding(12, 0, 12, 0);
            etichetaErori.Size = new Size(114, 32);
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
            etichetaTitluRezultate.Name = "etichetaTitluRezultate";
            etichetaTitluRezultate.Size = new Size(234, 32);
            etichetaTitluRezultate.TabIndex = 0;
            etichetaTitluRezultate.Text = "Rezultate verificare";
            etichetaTitluRezultate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panouReguli
            // 
            panouReguli.BackColor = Color.White;
            panouReguli.Controls.Add(tabelReguli);
            panouReguli.Controls.Add(etichetaTitluReguli);
            panouReguli.Dock = DockStyle.Top;
            panouReguli.Location = new Point(0, 0);
            panouReguli.Name = "panouReguli";
            panouReguli.Padding = new Padding(10);
            panouReguli.Size = new Size(1229, 180);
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
            tabelReguli.Dock = DockStyle.Fill;
            tabelReguli.Location = new Point(10, 42);
            tabelReguli.Name = "tabelReguli";
            tabelReguli.RowCount = 3;
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tabelReguli.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tabelReguli.Size = new Size(1209, 128);
            tabelReguli.TabIndex = 1;
            // 
            // bifaParanteze
            // 
            bifaParanteze.AutoSize = true;
            bifaParanteze.Checked = true;
            bifaParanteze.CheckState = CheckState.Checked;
            bifaParanteze.Location = new Point(3, 87);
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
            bifaComentarii.Location = new Point(607, 45);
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
            bifaEgal.Location = new Point(3, 45);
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
            bifaVar.Location = new Point(607, 3);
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
            bifaConsoleLog.Location = new Point(3, 3);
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
            bifaGhilimele.Location = new Point(607, 87);
            bifaGhilimele.Name = "bifaGhilimele";
            bifaGhilimele.Size = new Size(253, 36);
            bifaGhilimele.TabIndex = 9;
            bifaGhilimele.Text = "ghilimele neinchise";
            bifaGhilimele.UseVisualStyleBackColor = true;
            // 
            // etichetaTitluReguli
            // 
            etichetaTitluReguli.AutoSize = true;
            etichetaTitluReguli.Dock = DockStyle.Top;
            etichetaTitluReguli.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluReguli.Location = new Point(10, 10);
            etichetaTitluReguli.Name = "etichetaTitluReguli";
            etichetaTitluReguli.Size = new Size(235, 32);
            etichetaTitluReguli.TabIndex = 0;
            etichetaTitluReguli.Text = "Reguli de verificare";
            // 
            // tabIstoric
            // 
            tabIstoric.Controls.Add(splitIstoric);
            tabIstoric.Location = new Point(8, 46);
            tabIstoric.Name = "tabIstoric";
            tabIstoric.Padding = new Padding(3);
            tabIstoric.Size = new Size(1855, 776);
            tabIstoric.TabIndex = 1;
            tabIstoric.Text = "Istoric si raport";
            tabIstoric.UseVisualStyleBackColor = true;
            // 
            // splitIstoric
            // 
            splitIstoric.Dock = DockStyle.Fill;
            splitIstoric.Location = new Point(3, 3);
            splitIstoric.Name = "splitIstoric";
            // 
            // splitIstoric.Panel1
            // 
            splitIstoric.Panel1.Controls.Add(tabelIstoric);
            splitIstoric.Panel1.Controls.Add(panouPerioada);
            // 
            // splitIstoric.Panel2
            // 
            splitIstoric.Panel2.Controls.Add(casetaPrevizualizare);
            splitIstoric.Panel2.Controls.Add(etichetaTitluPrevizualizare);
            splitIstoric.Size = new Size(1849, 770);
            splitIstoric.SplitterDistance = 662;
            splitIstoric.TabIndex = 0;
            // 
            // tabelIstoric
            // 
            tabelIstoric.AllowUserToAddRows = false;
            tabelIstoric.AllowUserToDeleteRows = false;
            tabelIstoric.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelIstoric.BackgroundColor = Color.White;
            tabelIstoric.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabelIstoric.Columns.AddRange(new DataGridViewColumn[] { coloanaIstoricData, coloanaIstoricErori, coloanaIstoricAvertismente });
            tabelIstoric.Dock = DockStyle.Fill;
            tabelIstoric.Location = new Point(0, 210);
            tabelIstoric.Name = "tabelIstoric";
            tabelIstoric.ReadOnly = true;
            tabelIstoric.RowHeadersVisible = false;
            tabelIstoric.RowHeadersWidth = 82;
            tabelIstoric.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelIstoric.Size = new Size(662, 560);
            tabelIstoric.TabIndex = 1;
            // 
            // coloanaIstoricData
            // 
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
            panouPerioada.Controls.Add(butonSalveazaRaport);
            panouPerioada.Controls.Add(dataSfarsit);
            panouPerioada.Controls.Add(etichetaPanaLa);
            panouPerioada.Controls.Add(dataInceput);
            panouPerioada.Controls.Add(etichetaDeLa);
            panouPerioada.Controls.Add(etichetaTitluPerioada);
            panouPerioada.Dock = DockStyle.Top;
            panouPerioada.Location = new Point(0, 0);
            panouPerioada.Name = "panouPerioada";
            panouPerioada.Padding = new Padding(10);
            panouPerioada.Size = new Size(662, 210);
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
            butonSalveazaRaport.Name = "butonSalveazaRaport";
            butonSalveazaRaport.Size = new Size(625, 45);
            butonSalveazaRaport.TabIndex = 1;
            butonSalveazaRaport.Text = "Salveaza raport (.txt)";
            butonSalveazaRaport.UseVisualStyleBackColor = false;
            butonSalveazaRaport.Click += meniuSalveazaRaport_Click;
            // 
            // dataSfarsit
            // 
            dataSfarsit.Format = DateTimePickerFormat.Short;
            dataSfarsit.Location = new Point(340, 90);
            dataSfarsit.Name = "dataSfarsit";
            dataSfarsit.Size = new Size(300, 39);
            dataSfarsit.TabIndex = 18;
            dataSfarsit.ValueChanged += PerioadaSchimbata;
            // 
            // etichetaPanaLa
            // 
            etichetaPanaLa.AutoSize = true;
            etichetaPanaLa.Location = new Point(340, 55);
            etichetaPanaLa.Name = "etichetaPanaLa";
            etichetaPanaLa.Size = new Size(94, 32);
            etichetaPanaLa.TabIndex = 17;
            etichetaPanaLa.Text = "Pana la:";
            // 
            // dataInceput
            // 
            dataInceput.Format = DateTimePickerFormat.Short;
            dataInceput.Location = new Point(15, 90);
            dataInceput.Name = "dataInceput";
            dataInceput.Size = new Size(300, 39);
            dataInceput.TabIndex = 16;
            dataInceput.ValueChanged += PerioadaSchimbata;
            // 
            // etichetaDeLa
            // 
            etichetaDeLa.AutoSize = true;
            etichetaDeLa.Location = new Point(15, 55);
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
            etichetaTitluPerioada.Location = new Point(10, 10);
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
            casetaPrevizualizare.Multiline = true;
            casetaPrevizualizare.Name = "casetaPrevizualizare";
            casetaPrevizualizare.ReadOnly = true;
            casetaPrevizualizare.ScrollBars = ScrollBars.Vertical;
            casetaPrevizualizare.Size = new Size(1183, 738);
            casetaPrevizualizare.TabIndex = 1;
            // 
            // etichetaTitluPrevizualizare
            // 
            etichetaTitluPrevizualizare.AutoSize = true;
            etichetaTitluPrevizualizare.Dock = DockStyle.Top;
            etichetaTitluPrevizualizare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            etichetaTitluPrevizualizare.Location = new Point(0, 0);
            etichetaTitluPrevizualizare.Name = "etichetaTitluPrevizualizare";
            etichetaTitluPrevizualizare.Size = new Size(254, 32);
            etichetaTitluPrevizualizare.TabIndex = 0;
            etichetaTitluPrevizualizare.Text = "Previzualizare raport";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1871, 968);
            Controls.Add(tabControlPrincipal);
            Controls.Add(panouActiuni);
            Controls.Add(baraStatus);
            Controls.Add(menuStrip1);
            HelpButton = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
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
    }
}