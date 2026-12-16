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
            butonVerifica = new Button();
            etichetaSumar = new Label();
            listaProbleme = new ListBox();
            menuStrip1 = new MenuStrip();
            meniuFisier = new ToolStripMenuItem();
            meniuDeschide = new ToolStripMenuItem();
            meniuSalveazaRaport = new ToolStripMenuItem();
            meniuIesire = new ToolStripMenuItem();
            dataInceput = new DateTimePicker();
            dataSfarsit = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            baraStatus = new StatusStrip();
            etichetaStatusFisier = new ToolStripStatusLabel();
            etichetaStatusLinie = new ToolStripStatusLabel();
            etichetaStatusCaractere = new ToolStripStatusLabel();
            panouActiuni = new Panel();
            tabControlPrincipal = new TabControl();
            tabVerificare = new TabPage();
            tabIstoric = new TabPage();
            splitVerificare = new SplitContainer();
            casetaCod = new TextBox();
            panouReguli = new Panel();
            etichetaTitluReguli = new Label();
            tabelReguli = new TableLayoutPanel();
            bifaConsoleLog = new CheckBox();
            bifaVar = new CheckBox();
            bifaEgal = new CheckBox();
            bifaComentarii = new CheckBox();
            bifaParanteze = new CheckBox();
            bifaGhilimele = new CheckBox();
            menuStrip1.SuspendLayout();
            baraStatus.SuspendLayout();
            tabControlPrincipal.SuspendLayout();
            tabVerificare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitVerificare).BeginInit();
            splitVerificare.Panel1.SuspendLayout();
            splitVerificare.Panel2.SuspendLayout();
            splitVerificare.SuspendLayout();
            panouReguli.SuspendLayout();
            tabelReguli.SuspendLayout();
            SuspendLayout();
            // 
            // butonVerifica
            // 
            butonVerifica.Location = new Point(658, 508);
            butonVerifica.Name = "butonVerifica";
            butonVerifica.Size = new Size(150, 46);
            butonVerifica.TabIndex = 8;
            butonVerifica.Text = "Verifica";
            butonVerifica.UseVisualStyleBackColor = true;
            butonVerifica.Click += butonVerifica_Click;
            // 
            // etichetaSumar
            // 
            etichetaSumar.AutoSize = true;
            etichetaSumar.Location = new Point(748, 651);
            etichetaSumar.Name = "etichetaSumar";
            etichetaSumar.Size = new Size(0, 32);
            etichetaSumar.TabIndex = 9;
            // 
            // listaProbleme
            // 
            listaProbleme.FormattingEnabled = true;
            listaProbleme.HorizontalScrollbar = true;
            listaProbleme.Location = new Point(1125, 132);
            listaProbleme.Name = "listaProbleme";
            listaProbleme.Size = new Size(536, 612);
            listaProbleme.TabIndex = 10;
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
            // dataInceput
            // 
            dataInceput.Format = DateTimePickerFormat.Short;
            dataInceput.Location = new Point(628, 625);
            dataInceput.Name = "dataInceput";
            dataInceput.Size = new Size(400, 39);
            dataInceput.TabIndex = 12;
            // 
            // dataSfarsit
            // 
            dataSfarsit.Format = DateTimePickerFormat.Short;
            dataSfarsit.Location = new Point(628, 730);
            dataSfarsit.Name = "dataSfarsit";
            dataSfarsit.Size = new Size(400, 39);
            dataSfarsit.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(628, 579);
            label1.Name = "label1";
            label1.Size = new Size(74, 32);
            label1.TabIndex = 14;
            label1.Text = "De la:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(626, 691);
            label2.Name = "label2";
            label2.Size = new Size(94, 32);
            label2.TabIndex = 15;
            label2.Text = "Pana la:";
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
            baraStatus.ItemClicked += statusStrip1_ItemClicked;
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
            panouActiuni.Dock = DockStyle.Top;
            panouActiuni.Location = new Point(0, 40);
            panouActiuni.Name = "panouActiuni";
            panouActiuni.Size = new Size(1871, 56);
            panouActiuni.TabIndex = 17;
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
            // tabIstoric
            // 
            tabIstoric.Location = new Point(8, 46);
            tabIstoric.Name = "tabIstoric";
            tabIstoric.Padding = new Padding(3);
            tabIstoric.Size = new Size(1855, 776);
            tabIstoric.TabIndex = 1;
            tabIstoric.Text = "Istoric si raport";
            tabIstoric.UseVisualStyleBackColor = true;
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1871, 968);
            Controls.Add(tabControlPrincipal);
            Controls.Add(panouActiuni);
            Controls.Add(baraStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataSfarsit);
            Controls.Add(dataInceput);
            Controls.Add(listaProbleme);
            Controls.Add(etichetaSumar);
            Controls.Add(butonVerifica);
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
            tabControlPrincipal.ResumeLayout(false);
            tabVerificare.ResumeLayout(false);
            splitVerificare.Panel1.ResumeLayout(false);
            splitVerificare.Panel1.PerformLayout();
            splitVerificare.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitVerificare).EndInit();
            splitVerificare.ResumeLayout(false);
            panouReguli.ResumeLayout(false);
            panouReguli.PerformLayout();
            tabelReguli.ResumeLayout(false);
            tabelReguli.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button butonVerifica;
        private Label etichetaSumar;
        private ListBox listaProbleme;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem meniuFisier;
        private ToolStripMenuItem meniuDeschide;
        private ToolStripMenuItem meniuSalveazaRaport;
        private ToolStripMenuItem meniuIesire;
        private DateTimePicker dataInceput;
        private DateTimePicker dataSfarsit;
        private Label label1;
        private Label label2;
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
    }
}