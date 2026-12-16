using System.Windows.Forms.Design;
using VerificatorCod.Library;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        private List<Verificare> istoric = new List<Verificare>();
        private string caleIstoric = Path.Combine(AppContext.BaseDirectory, "istoric.json");
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            istoric = ManagerIstoric.Incarca(caleIstoric);
            ActualizeazaIstoric();
        }

        private void butonVerifica_Click(object sender, EventArgs e)
        {
            string cod = casetaCod.Text.ReplaceLineEndings("\n");

            List<Problema> probleme = new List<Problema>();

            if (string.IsNullOrWhiteSpace(cod))
            {
                MessageBox.Show("Introdu un cod JavaScript.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                casetaCod.Focus();
                return;
            }

            if (cod.Length > 100000)
            {
                MessageBox.Show("Codul este prea lung (maxim 100000 de caractere).", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                casetaCod.Focus();
                return;
            }

            string codFaraComentarii = RegulileJavaScript.ScoateComentariile(cod);
            string codFaraSiruri = RegulileJavaScript.ScoateSirurile(codFaraComentarii);
            int contor = 0;

            if (bifaConsoleLog.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaConsoleLog(codFaraSiruri));
                contor++;
            }
            if (bifaVar.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaVar(codFaraSiruri));
                contor++;
            }
            if (bifaEgal.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaEgal(codFaraComentarii));
                contor++;
            }
            if (bifaComentarii.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaComentariu(cod));
                contor++;
            }
            if (bifaGhilimele.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaGhilimele(codFaraComentarii));
                contor++;
            }
            if (bifaParanteze.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaParanteze(codFaraComentarii));
                contor++;
            }

            if (contor == 0)
            {
                MessageBox.Show("Bifeaza cel putin o regula.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                bifaConsoleLog.Focus();
                return;
            }

            probleme.Sort((prima, aDoua) => prima.NumarLinie.CompareTo(aDoua.NumarLinie));

            tabelProbleme.Rows.Clear();

            int numarErori = 0;
            int numarAvertismente = 0;

            foreach (Problema problema in probleme)
            {
                int indexRand = tabelProbleme.Rows.Add(problema.Tip, problema.NumarLinie, problema.Mesaj, problema.NumeRegula);

                if (problema.Tip == TipProblema.Eroare)
                {
                    numarErori++;
                    tabelProbleme.Rows[indexRand].DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    numarAvertismente++;
                    tabelProbleme.Rows[indexRand].DefaultCellStyle.ForeColor = Color.SaddleBrown;

                }
            }

            etichetaErori.Text = $"{numarErori} erori";
            etichetaAvertismente.Text = $"{numarAvertismente} avertismente";

            istoric.Add(new Verificare(DateTime.Now, cod, probleme));
            ManagerIstoric.Salveaza(istoric, caleIstoric);

            ActualizeazaIstoric();
        }

        private void ActualizeazaIstoric()
        {
            tabelIstoric.Rows.Clear();

            for (int i = istoric.Count - 1; i >= 0; i--)
            {
                Verificare verificare = istoric[i];
                int numarErori = 0;
                int numarAvertismente = 0;

                foreach (Problema problema in verificare.Probleme)
                {
                    if (problema.Tip == TipProblema.Eroare)
                    {
                        numarErori++;
                    }
                    else
                    {
                        numarAvertismente++;
                    }
                }
                tabelIstoric.Rows.Add(verificare.Data.ToString("dd.MM.yyyy HH:mm"), numarErori, numarAvertismente);
            }
            tabIstoric.Text = $"Istoric si raport ({istoric.Count})";
            ActualizeazaPrevizualizare();
        }

        private void ActualizeazaPrevizualizare()
        {
            if (dataInceput.Value.Date > dataSfarsit.Value.Date)
            {
                casetaPrevizualizare.Text = "Data de inceput trebuie sa fie inainte de data de sfarsit.";
                return;
            }

            casetaPrevizualizare.Text = GeneratorRaport.GenereazaRaport(istoric, dataInceput.Value, dataSfarsit.Value);
        }

        private void meniuDeschide_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogDeschide = new OpenFileDialog();
            dialogDeschide.Filter = "Fisiere JavaScript (*.js)|*.js|Toate fisierele (*.*)|*.*";
            if (dialogDeschide.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(dialogDeschide.FileName);
                text = text.ReplaceLineEndings("\r\n");
                casetaCod.Text = text;
            }
        }

        private void meniuSalveazaRaport_Click(object sender, EventArgs e)
        {
            if (dataInceput.Value.Date > dataSfarsit.Value.Date)
            {
                MessageBox.Show("Data de inceput trebuie sa fie inainte de data de sfarsit.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            SaveFileDialog dialogSalveaza = new SaveFileDialog();
            dialogSalveaza.Filter = "Fisier text (*.txt)|*.txt";
            dialogSalveaza.FileName = "raport.txt";

            if (dialogSalveaza.ShowDialog() == DialogResult.OK)
            {
                string raport = GeneratorRaport.GenereazaRaport(istoric, dataInceput.Value, dataSfarsit.Value);
                File.WriteAllText(dialogSalveaza.FileName, raport);
                MessageBox.Show("Raportul a fost salvat.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }


        }

        private void meniuIesire_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tabelReguli_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PerioadaSchimbata(object sender, EventArgs e)
        {
            ActualizeazaPrevizualizare();
        }
    }
}