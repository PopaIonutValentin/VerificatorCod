using VerificatorCod.Library;
namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string codTest = "var total = 0;\nlet variabila = 5;\nvar nume = \"Ana\";";

            List<Problema> problema = new List<Problema>();

            problema = RegulileJavaScript.VerificaVar(codTest);

            foreach (Problema p in problema)
            {
                MessageBox.Show(p.ToString());
            }
        }
    }
}
