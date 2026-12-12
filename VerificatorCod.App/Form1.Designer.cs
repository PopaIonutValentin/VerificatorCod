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
            casetaCod = new TextBox();
            bifaConsoleLog = new CheckBox();
            bifaVar = new CheckBox();
            bifaEgal = new CheckBox();
            bifaComentarii = new CheckBox();
            bifaGhilimele = new CheckBox();
            bifaParanteze = new CheckBox();
            butonVerifica = new Button();
            etichetaSumar = new Label();
            listaProbleme = new ListBox();
            SuspendLayout();
            // 
            // casetaCod
            // 
            casetaCod.AcceptsTab = true;
            casetaCod.Font = new Font("Consolas", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            casetaCod.Location = new Point(128, 131);
            casetaCod.Multiline = true;
            casetaCod.Name = "casetaCod";
            casetaCod.ScrollBars = ScrollBars.Both;
            casetaCod.Size = new Size(463, 588);
            casetaCod.TabIndex = 1;
            casetaCod.WordWrap = false;
            // 
            // bifaConsoleLog
            // 
            bifaConsoleLog.AutoSize = true;
            bifaConsoleLog.Checked = true;
            bifaConsoleLog.CheckState = CheckState.Checked;
            bifaConsoleLog.Location = new Point(642, 132);
            bifaConsoleLog.Name = "bifaConsoleLog";
            bifaConsoleLog.Size = new Size(222, 36);
            bifaConsoleLog.TabIndex = 2;
            bifaConsoleLog.Text = "console.log uitat";
            bifaConsoleLog.UseVisualStyleBackColor = true;
            // 
            // bifaVar
            // 
            bifaVar.AutoSize = true;
            bifaVar.Checked = true;
            bifaVar.CheckState = CheckState.Checked;
            bifaVar.Location = new Point(642, 174);
            bifaVar.Name = "bifaVar";
            bifaVar.RightToLeft = RightToLeft.No;
            bifaVar.Size = new Size(277, 36);
            bifaVar.TabIndex = 3;
            bifaVar.Text = "var in loc de let/const";
            bifaVar.UseVisualStyleBackColor = true;
            // 
            // bifaEgal
            // 
            bifaEgal.AutoSize = true;
            bifaEgal.Checked = true;
            bifaEgal.CheckState = CheckState.Checked;
            bifaEgal.Location = new Point(642, 216);
            bifaEgal.Name = "bifaEgal";
            bifaEgal.Size = new Size(232, 36);
            bifaEgal.TabIndex = 4;
            bifaEgal.Text = "== in loc de ===";
            bifaEgal.UseVisualStyleBackColor = true;
            // 
            // bifaComentarii
            // 
            bifaComentarii.AutoSize = true;
            bifaComentarii.Checked = true;
            bifaComentarii.CheckState = CheckState.Checked;
            bifaComentarii.Location = new Point(642, 258);
            bifaComentarii.Name = "bifaComentarii";
            bifaComentarii.Size = new Size(267, 36);
            bifaComentarii.TabIndex = 5;
            bifaComentarii.Text = "comentarii neinchise";
            bifaComentarii.UseVisualStyleBackColor = true;
            // 
            // bifaGhilimele
            // 
            bifaGhilimele.AutoSize = true;
            bifaGhilimele.Checked = true;
            bifaGhilimele.CheckState = CheckState.Checked;
            bifaGhilimele.Location = new Point(642, 300);
            bifaGhilimele.Name = "bifaGhilimele";
            bifaGhilimele.Size = new Size(253, 36);
            bifaGhilimele.TabIndex = 6;
            bifaGhilimele.Text = "ghilimele neinchise";
            bifaGhilimele.UseVisualStyleBackColor = true;
            // 
            // bifaParanteze
            // 
            bifaParanteze.AutoSize = true;
            bifaParanteze.Checked = true;
            bifaParanteze.CheckState = CheckState.Checked;
            bifaParanteze.Location = new Point(642, 342);
            bifaParanteze.Name = "bifaParanteze";
            bifaParanteze.Size = new Size(151, 36);
            bifaParanteze.TabIndex = 7;
            bifaParanteze.Text = "paranteze";
            bifaParanteze.UseVisualStyleBackColor = true;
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1871, 968);
            Controls.Add(listaProbleme);
            Controls.Add(etichetaSumar);
            Controls.Add(butonVerifica);
            Controls.Add(bifaParanteze);
            Controls.Add(bifaGhilimele);
            Controls.Add(bifaComentarii);
            Controls.Add(bifaEgal);
            Controls.Add(bifaVar);
            Controls.Add(bifaConsoleLog);
            Controls.Add(casetaCod);
            HelpButton = true;
            Name = "Form1";
            Text = "Verificator cod JavaScript";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox casetaCod;
        private CheckBox bifaConsoleLog;
        private CheckBox bifaVar;
        private CheckBox bifaEgal;
        private CheckBox bifaComentarii;
        private CheckBox bifaGhilimele;
        private CheckBox bifaParanteze;
        private Button butonVerifica;
        private Label etichetaSumar;
        private ListBox listaProbleme;
    }
}
