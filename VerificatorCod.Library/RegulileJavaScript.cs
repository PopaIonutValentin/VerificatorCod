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
    }
}
