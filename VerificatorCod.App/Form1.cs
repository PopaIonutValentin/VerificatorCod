using VerificatorCod.Library;
namespace VerificatorCod.App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Problema problema = new Problema(3, TipProblema.Avertisment, "Paranteza ( nu este inchisa", "RegulaParanteze");

            MessageBox.Show(problema.ToString());
        }
    }
}
