using System.Windows.Forms.Design;
using VerificatorCod.Library;
using Newtonsoft.Json;
using System.ComponentModel;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        private List<Verificare> istoric = new List<Verificare>();
        private string caleIstoric = Path.Combine(AppContext.BaseDirectory, "istoric.json");
        public Form1()
        {
            InitializeComponent();
            tabelProbleme.RowTemplate.Height = 44;
            tabelIstoric.RowTemplate.Height = 44;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                istoric = ManagerIstoric.Incarca(caleIstoric);
            }
            catch (JsonException)
            {
                File.Copy(caleIstoric, caleIstoric + ".bak", true);
                istoric = new List<Verificare>();
                MessageBox.Show("Fisierul istoric.json este deteriorat si nu a putut fi citit.\nAm facut o copie de siguranta in istoric.json.bak si pornim cu un istoric gol.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            int numarReguliBifate = 0;

            if (bifaConsoleLog.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaConsoleLog(codFaraSiruri));
                numarReguliBifate++;
            }
            if (bifaVar.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaVar(codFaraSiruri));
                numarReguliBifate++;
            }
            if (bifaEgal.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaEgal(codFaraComentarii));
                numarReguliBifate++;
            }
            if (bifaComentarii.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaComentariu(cod));
                numarReguliBifate++;
            }
            if (bifaGhilimele.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaGhilimele(codFaraComentarii));
                numarReguliBifate++;
            }
            if (bifaParanteze.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaParanteze(codFaraComentarii));
                numarReguliBifate++;
            }
            if (bifaNode.Checked)
            {
                try
                {
                    probleme.AddRange(VerificatorNode.VerificaSintaxa(cod));
                }
                catch (Win32Exception)
                {
                    MessageBox.Show("Node.js nu este instalat pe acest calculator. Instaleaza-l de pe nodejs.org sau debifeaza regula \"sintaxa (Node.js)\".", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                numarReguliBifate++;
            }


            if (numarReguliBifate == 0)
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

            try
            {
                ManagerIstoric.Salveaza(istoric, caleIstoric);
            }
            catch (IOException)
            {
                MessageBox.Show("Istoricul nu a putut fi salvat. Verificarea este afisata, dar nu va aparea in istoric dupa repornire.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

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
            etichetaStatusFisier.Text = "Fisier: " + Path.GetFileName(dialogDeschide.FileName);
            if (dialogDeschide.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string text = File.ReadAllText(dialogDeschide.FileName);
                    text = text.ReplaceLineEndings("\r\n");
                    casetaCod.Text = text;
                    etichetaStatusFisier.Text = "Fisier: " + Path.GetFileName(dialogDeschide.FileName);
                }
                catch (IOException)
                {
                    MessageBox.Show("Fisierul nu a putut fi citit. Poate este deschis in alt program.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("Nu ai drept de citire pentru acest fisier.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                try
                {
                    string raport = GeneratorRaport.GenereazaRaport(istoric, dataInceput.Value, dataSfarsit.Value);
                    File.WriteAllText(dialogSalveaza.FileName, raport);
                    MessageBox.Show("Raportul a fost salvat.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    MessageBox.Show("Raportul nu a putut fi salvat. Poate fisierul este deschis in alt program.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("Nu ai drept de scriere in acest folder. Alege alt loc.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }


        }

        private void meniuIesire_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void PerioadaSchimbata(object sender, EventArgs e)
        {
            ActualizeazaPrevizualizare();
        }

        private void butonDemo_Click(object sender, EventArgs e)
        {
            string codDemo =
    "var scor = 10;\r\n" +
    "let nota = 9;\r\n" +
    "if (nota == 10) {\r\n" +
    "    console.log(\"Nota maxima\");\r\n" +
    "}\r\n" +
    "let mesaj = \"Felicitari;\r\n" +
    "let lista = [1, 2, 3;\r\n" +
    "/* comentariu lasat deschis";

            casetaCod.Text = codDemo;
            etichetaStatusFisier.Text = "Fisier: cod demo";
        }

        private void tabelProbleme_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int numarLinie = Convert.ToInt32(tabelProbleme.Rows[e.RowIndex].Cells["coloanaLinie"].Value);
            int indexLinie = numarLinie - 1;

            if (indexLinie < 0 || indexLinie >= casetaCod.Lines.Length)
            {
                return;
            }

            int start = casetaCod.GetFirstCharIndexFromLine(indexLinie);
            int lungime = casetaCod.Lines[indexLinie].Length;

            casetaCod.Focus();
            casetaCod.Select(start, lungime);
            casetaCod.ScrollToCaret();
            etichetaStatusLinie.Text = $"Linia {numarLinie} selectata";
        }

        private void casetaCod_TextChanged(object sender, EventArgs e)
        {
            int numarCaractere = casetaCod.Text.ReplaceLineEndings("\n").Length;
            etichetaStatusCaractere.Text = $"Caractere: {numarCaractere} / 100000";
            ActualizeazaLiniaCurenta();
        }

        private void casetaCod_KeyUp(object sender, KeyEventArgs e)
        {
            ActualizeazaLiniaCurenta();
        }

        private void casetaCod_Click(object sender, EventArgs e)
        {
            ActualizeazaLiniaCurenta();
        }

        private void ActualizeazaLiniaCurenta()
        {
            int linie = casetaCod.GetLineFromCharIndex(casetaCod.SelectionStart) + 1;
            etichetaStatusLinie.Text = $"Linia {linie}";
        }

        private void butonGenereaza_Click(object sender, EventArgs e)
        {
            string cod = casetaCod.Text.ReplaceLineEndings("\n");

            if(string.IsNullOrWhiteSpace(cod))
            {
                MessageBox.Show("Nu exista cod de reparat. Scrie sau deschide cod in tab-ul Verificare.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!bifaStergeComentarii.Checked && !bifaStergeConsoleLog.Checked && !bifaVarInLet.Checked && !bifaEgalStrict.Checked)
            {
                MessageBox.Show("Bifeaza cel putin o reparare.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> rezumat = new List<string>();
            int numarModificari;

            if (bifaStergeComentarii.Checked)
            {
                cod = ReparatorCod.StergeComentariile(cod, out numarModificari);
                rezumat.Add($"{numarModificari} linii cu comentarii curatate");
            }
            if (bifaStergeConsoleLog.Checked)
            {
                cod = ReparatorCod.StergeConsoleLog(cod, out numarModificari);
                rezumat.Add($"{numarModificari} console.log sterse");
            }
            if (bifaVarInLet.Checked)
            {
                cod = ReparatorCod.InlocuiesteVar(cod, out numarModificari);
                rezumat.Add($"{numarModificari} var inlocuite cu let");
            }
            if (bifaEgalStrict.Checked)
            {
                cod = ReparatorCod.InlocuiesteEgal(cod, out numarModificari);
                rezumat.Add($"{numarModificari} == si != inlocuite");
            }

            casetaCodReparat.Text = cod.ReplaceLineEndings("\r\n");
            etichetaRezumat.Text = "S-au facut: " + string.Join(", ", rezumat) + ".";
        }
        private void butonAplica_Click(object sender, EventArgs e)
        {
            if (casetaCodReparat.Text == "")
            {
                MessageBox.Show("Apasa intai Genereaza.", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            casetaCod.Text = casetaCodReparat.Text;
            casetaCodReparat.Text = "";
            etichetaRezumat.Text = "";
            tabControlPrincipal.SelectedTab = tabVerificare;
            butonVerifica_Click(sender, e);
        }
    }
}