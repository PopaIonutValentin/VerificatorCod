using System;
using System.Collections.Generic;
using System.Text;

namespace VerificatorCod.Library
{
    public class RegulileJavaScript
    {
        public static List<Problema> VerificaConsoleLog(string cod)
        {
            string[] text;
            
            text = cod.Split('\n');

            List<Problema> probleme = new List<Problema>();

            for (int i = 0; i < text.Length; i++) 
            {

                if (text[i].Contains("console.log"))
                {
                    probleme.Add(new Problema(i+1, TipProblema.Avertisment, "console.log uitat in cod", "RegulaConsoleLog"));
                }
            }

            return probleme;
        }

        public static List<Problema> VerificaVar(string cod)
        {
            string[] text;

            text = cod.Split('\n');

            List<Problema> probleme = new List<Problema>();

            for (int i = 0; i < text.Length; i++)
            {

                string[] cuvinte = text[i].Split(' ');

                for (int j = 0; j < cuvinte.Length; j++)
                {
                    if (cuvinte[j] == "var")
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Avertisment, "foloseste let sau const in loc de var", "RegulaVar"));
                        break;
                    }
                }
            }

            return probleme;
        }
    }
}
