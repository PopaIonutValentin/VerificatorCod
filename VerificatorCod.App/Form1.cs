using VerificatorCod.Library;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string codTest = "let a = 1; /* scurt */\n/* lung\n   pe doua linii */\nlet b = 2;\n/* neinchis\nlet c = 3;";

            List<Problema> probleme = RegulileJavaScript.VerificaComentariu(codTest);

            foreach (Problema problema in probleme)
            {
                MessageBox.Show(problema.ToString());
            }
        }
    }
}