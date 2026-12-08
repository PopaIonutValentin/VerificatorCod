using VerificatorCod.Library;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string codTest = "let a = \"ok\";\nlet b = 'ok';\nlet c = \"neinchis;\nlet d = 'it\\'s ok';\nlet e = \"spune 'salut'\";\nlet f = 'neinchis;\nlet g = \"prima \\\na doua\";";

            List<Problema> probleme = RegulileJavaScript.VerificaGhilimele(codTest);

            foreach (Problema problema in probleme)
            {
                MessageBox.Show(problema.ToString());
            }
        }
    }
}