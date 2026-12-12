using VerificatorCod.Library;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void butonVerifica_Click(object sender, EventArgs e)
        {
            string cod = casetaCod.Text.ReplaceLineEndings("\n");

            List <Problema> probleme = new List <Problema>();

            if(bifaConsoleLog.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaConsoleLog(cod));
            }
            if (bifaVar.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaVar(cod));
            }
            if (bifaEgal.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaEgal(cod));
            }
            if (bifaComentarii.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaComentariu(cod));
            }
            if (bifaGhilimele.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaGhilimele(cod));
            }
            if (bifaParanteze.Checked)
            {
                probleme.AddRange(RegulileJavaScript.VerificaParanteze(cod));
            }

            probleme.Sort((prima, aDoua) => prima.NumarLinie.CompareTo(aDoua.NumarLinie));
            listaProbleme.Items.Clear();

            int numarErori = 0;
            int numarAvertismente = 0;

            foreach(Problema problema in probleme)
            {
                listaProbleme.Items.Add(problema);

                if(problema.Tip == TipProblema.Eroare)
                {
                    numarErori++;
                }
                else
                {
                    numarAvertismente++;
                }
            }

            if(probleme.Count == 0 )
            {
                etichetaSumar.Text = "Nicio problema gasita";
            }
            else
            {
                etichetaSumar.Text = $"{numarErori} erori, {numarAvertismente} avertismente";
            }

        }
    }
}