using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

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
                    probleme.Add(new Problema(i + 1, TipProblema.Avertisment, "console.log uitat in cod", "RegulaConsoleLog"));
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


        public static List<Problema> VerificaEgal(string cod)
        {
            string[] linii = cod.Split('\n');
            List<Problema> probleme = new List<Problema>();

            for (int i = 0; i < linii.Length; i++)
            {
                string linie = linii[i];
                char ghilimeaDeschisa = ' ';

                for (int j = 0; j < linie.Length; j++)
                {
                    if (ghilimeaDeschisa == ' ' && (linie[j] == '"' || linie[j] == '\'' || linie[j] == '`'))
                    {
                        ghilimeaDeschisa = linie[j];
                        continue;
                    }

                    if (ghilimeaDeschisa != ' ')
                    {
                        if (linie[j] == ghilimeaDeschisa)
                        {
                            ghilimeaDeschisa = ' ';
                        }
                        continue;
                    }

                    if (linie[j] != '=')
                    {
                        continue;
                    }

                    int numarEgaluri = 0;
                    while (j + numarEgaluri < linie.Length && linie[j + numarEgaluri] == '=')
                    {
                        numarEgaluri++;
                    }

                    bool areSemnulExclamarii = j > 0 && linie[j - 1] == '!';

                    if (numarEgaluri == 2 && !areSemnulExclamarii)
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Avertisment, "foloseste === in loc de ==", "RegulaEgal"));
                    }
                    else if (numarEgaluri == 1 && areSemnulExclamarii)
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Avertisment, "foloseste !== in loc de !=", "RegulaEgal"));
                    }
                    else if (numarEgaluri > 3)
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Eroare, "operator invalid: prea multe =", "RegulaEgal"));
                    }

                    j += numarEgaluri - 1;
                }
            }

            return probleme;
        }

        public static List<Problema> VerificaComentariu(string cod)
        {
            List<Problema> probleme = new List<Problema>();

            string[] linii = cod.Split('\n');

            bool comentarii = false;

            int contor = 0;

            for (int i = 0; i < linii.Length; i++)
            {
                string linie = linii[i];


                for (int j = 0; j < linie.Length - 1; j++)
                {
                   
                    if (linie[j] == '/' && linie[j + 1] == '*')
                    {
                        comentarii = true;
                        contor = i;

                    }
                    if (linie[j] == '*' && linie[j + 1] == '/')
                    {
                        comentarii = false;

                    }
                }
            }

            if (comentarii)
            {
                probleme.Add(new Problema(contor + 1, TipProblema.Eroare, "inchide comentariu ", "RegulaComentariului"));
            }

            return probleme;
        }
    }
}
