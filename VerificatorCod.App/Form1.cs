using VerificatorCod.Library;

namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string codTest = "if (a == b) {}\nif (a === b) {}\nif (a != b) {}\nif (a !== b) {}\nlet x = 5;\nlet s = \"==\";\nif (a==b && c!=d) {}\nif (a ==== b) {}\nlet t = 'a == b';\nlet u = \"it's == ok\";";

            List<Problema> probleme = RegulileJavaScript.VerificaEgal(codTest);

            foreach (Problema problema in probleme)
            {
                MessageBox.Show(problema.ToString());
            }
        }
    }
}