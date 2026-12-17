using System.Diagnostics;

namespace VerificatorCod.Library
{
    public class VerificatorNode
    {
        public static List<Problema> VerificaSintaxa(string cod)
        {
            List<Problema> probleme = new List<Problema>();
            string caleFisier = Path.Combine(Path.GetTempPath(), "VerificatorCod_temp.js");

            try
            {
                File.WriteAllText(caleFisier, cod);

                using (Process proces = new Process())
                {
                    proces.StartInfo.FileName = "node";
                    proces.StartInfo.ArgumentList.Add("--check");
                    proces.StartInfo.ArgumentList.Add(caleFisier);
                    proces.StartInfo.UseShellExecute = false;
                    proces.StartInfo.RedirectStandardError = true;
                    proces.StartInfo.CreateNoWindow = true;

                    proces.Start();
                    string textEroare = proces.StandardError.ReadToEnd();
                    proces.WaitForExit();

                    if(proces.ExitCode != 0)
                    {
                        int numarLinie = 1;
                        string mesaj = "eroare de sintaxa";
                        string[] randuri = textEroare.ReplaceLineEndings("\n").Split('\n');

                        foreach(string rand in randuri)
                        {
                            if(rand.StartsWith(caleFisier + ":"))
                            {
                                if(int.TryParse(rand.Substring(caleFisier.Length+1), out int linieGasita))
                                {
                                    numarLinie = linieGasita;
                                }
                            }

                            if (rand.StartsWith("SyntaxError"))
                            {
                                mesaj = rand;
                            }
                        }

                        probleme.Add(new Problema(numarLinie, TipProblema.Eroare, mesaj, "RegulaNode"));
                    }
                }

            }
            finally
            {
                File.Delete(caleFisier);
            }

            return probleme;
        }
    }
}
