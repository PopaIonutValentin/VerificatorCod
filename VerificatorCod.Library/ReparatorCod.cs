using System.Text;

namespace VerificatorCod.Library
{
    public class ReparatorCod
    {
        public static string StergeConsoleLog(string cod, out int numarModificari)
        {
            numarModificari = 0;
            string codMascat = RegulileJavaScript.ScoateSirurile(RegulileJavaScript.ScoateComentariile(cod));
            string[] linii = cod.Split('\n');
            string[] liniiMascate = codMascat.Split('\n');
            List<string> liniiRamase = new List<string>();

            for(int i = 0; i < linii.Length; i++)
            {
                string linieMascata = liniiMascate[i].Trim();
                int pozitiePunctSiVirgula = linieMascata.IndexOf(";");
                bool oSinguraInstructiune = pozitiePunctSiVirgula == -1 || pozitiePunctSiVirgula == linieMascata.Length - 1;

                if (linieMascata.StartsWith("console.log(") && linieMascata.TrimEnd(';').EndsWith(")") && oSinguraInstructiune)
                {
                    numarModificari++;
                }
                else
                {
                    liniiRamase.Add(linii[i]);
                }
            }

            return string.Join("\n", liniiRamase);
        }

        public static string StergeComentariile(string cod, out int numarModificari)
        {
            numarModificari = 0;
            string codFaraComentarii = RegulileJavaScript.ScoateComentariile(cod);
            string[] linii = cod.Split('\n');
            string[] liniiFaraComentarii = codFaraComentarii.Split('\n');
            List<string> liniiRamase = new List<string>();

            for (int i = 0; i < linii.Length; i++)
            {
                string linieNoua = liniiFaraComentarii[i].TrimEnd();

                if (linieNoua != linii[i].TrimEnd())
                {
                    numarModificari++;
                }

                if (linieNoua.Trim() == "" && linii[i].Trim() != "")
                {
                    continue;
                }

                liniiRamase.Add(linieNoua);
            }

            return string.Join("\n", liniiRamase);
        }

        public static string InlocuiesteVar(string cod, out int numarModificari)
        {
            numarModificari = 0;
            string codMascat = RegulileJavaScript.ScoateSirurile(RegulileJavaScript.ScoateComentariile(cod));
            char[] caractere = cod.ToCharArray();

            for (int i = 0; i+3 < caractere.Length; i++)
            {
                if(codMascat.Substring(i, 3) != "var")
                {
                    continue;
                }

                bool inceputDeCuvant = i == 0 || (!char.IsLetterOrDigit(codMascat[i - 1]) && codMascat[i - 1] != '_' && codMascat[i - 1] != '$' && codMascat[i - 1] != '.');
                bool urmeazaSpatiu = char.IsWhiteSpace(codMascat[i + 3]);

                if(inceputDeCuvant && urmeazaSpatiu)
                {
                    caractere[i] = 'l';
                    caractere[i + 1] = 'e';
                    caractere[i + 2] = 't';
                    numarModificari++;
                }
            }
            return new string(caractere);
        }

        public static string InlocuiesteEgal(string cod, out int numarModificari)
        {
            numarModificari = 0;
            string codMascat = RegulileJavaScript.ScoateSirurile(RegulileJavaScript.ScoateComentariile(cod));
            StringBuilder rezultat = new StringBuilder();

            for (int i = 0; i < cod.Length; i++)
            {
                bool esteEgalSauSemnExclamare = codMascat[i] == '=' || codMascat[i] == '!';
                bool urmeazaEgal = i + 1 < codMascat.Length && codMascat[i + 1] == '=';
                bool urmeazaAlTreileaEgal = i + 2 < codMascat.Length && codMascat[i + 2] == '=';
                bool inainteEsteEgalSauSemnExclamare = i > 0 && (codMascat[i - 1] == '=' || codMascat[i - 1] == '!');

                if (esteEgalSauSemnExclamare && urmeazaEgal && !urmeazaAlTreileaEgal && !inainteEsteEgalSauSemnExclamare)
                {
                    rezultat.Append(cod[i]);
                    rezultat.Append("==");
                    i++;
                    numarModificari++;
                }
                else
                {
                    rezultat.Append(cod[i]);
                }

            }

            return rezultat.ToString();

        }
    }
}
