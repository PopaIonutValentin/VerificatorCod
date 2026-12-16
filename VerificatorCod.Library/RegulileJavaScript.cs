using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

                string[] cuvinte = text[i].Split(new char[] { ' ', '\t', '(', ';' });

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
            bool backtick = false;

            for (int i = 0; i < linii.Length; i++)
            {
                string linie = linii[i];
                bool ghilimele = false;
                bool apostrof = false;

                for (int j = 0; j < linie.Length; j++)
                {
                    if (linie[j] == '\\' && (ghilimele || apostrof || backtick))
                    {
                        j++;
                        continue;
                    }

                    if (linie[j] == '"' && apostrof == false && backtick == false)
                    {
                        ghilimele = !ghilimele;
                        continue;
                    }

                    if (linie[j] == '\'' && ghilimele == false && backtick == false)
                    {
                        apostrof = !apostrof;
                        continue;
                    }

                    if (linie[j] == '`' && ghilimele == false && apostrof == false)
                    {
                        backtick = !backtick;
                        continue;
                    }

                    if (ghilimele || apostrof || backtick)
                    {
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
            int linieComentariu = 0;
            bool backtick = false;

            for (int i = 0; i < linii.Length; i++)
            {
                string linie = linii[i];
                bool ghilimele = false;
                bool apostrof = false;


                for (int j = 0; j < linie.Length; j++)
                {
                   if (comentarii)
                   {
                        if (linie[j] == '*' && j+1 < linie.Length &&  linie[j+1] == '/')
                        {
                            comentarii = false;
                            j++;
                        }
                        continue;
                   }

                    if (linie[j] == '\\' && (ghilimele || apostrof || backtick))
                    {
                        j++;
                        continue;
                    }

                    if (linie[j] == '"' && apostrof == false && backtick == false)
                    {
                        ghilimele = !ghilimele;
                        continue;
                    }

                    if (linie[j] == '\'' && ghilimele == false && backtick == false)
                    {
                        apostrof = !apostrof;
                        continue;
                    }

                    if(linie[j] == '`' && ghilimele == false && apostrof == false)
                    {
                        backtick = !backtick;
                        continue;
                    }

                    if (ghilimele || apostrof || backtick)
                    {
                        continue;
                    }

                    if (linie[j] == '/' && j + 1 < linie.Length && linie[j + 1] == '/')
                    {
                        break;
                    }

                    if (linie[j] == '/' &&  j + 1 < linie.Length && linie[j+1] == '*')
                    {
                        comentarii = true;
                        linieComentariu = i + 1;
                        j++;
                    }
                }
            }

            if (comentarii)
            {
                probleme.Add(new Problema(linieComentariu, TipProblema.Eroare, "inchide comentariul", "RegulaComentariului"));
            }

            return probleme;
        }

        public static List<Problema> VerificaGhilimele(string cod)
        {
            List <Problema> probleme = new List<Problema>();

            string[] linii = cod.Split("\n");

            bool ghilimele = false;
            bool apostrof = false;
            bool backtick = false;
            int linieBacktick = 0;

            for (int i = 0; i < linii.Length; i++)
            {
                
                string linie = linii[i].TrimEnd('\r');
                for (int j = 0; j < linie.Length; j++)
                {
                    if (linie[j] == '\\' && (ghilimele || apostrof || backtick))
                    {
                        j++;
                        continue;
                    }

                    if (linie[j] == '"' && apostrof == false && backtick == false)
                    {
                        ghilimele = !ghilimele;
                    }
                    if(linie[j] == '\'' && ghilimele == false && backtick == false)
                    {
                        apostrof = !apostrof;
                    }
                    if (linie[j] == '`' &&  ghilimele == false &&  apostrof == false)
                    {
                        backtick = !backtick;
                        if(backtick)
                        {
                            linieBacktick = i + 1;
                        }
                    }

                }
                if (ghilimele && (linie.Length == 0 || linie[linie.Length - 1] != '\\'))
                {
                    ghilimele = false;
                    probleme.Add(new Problema(i + 1, TipProblema.Eroare, "inchide ghilimelele", "RegulaGhilimele"));
                }
                if (apostrof && (linie.Length == 0 || linie[linie.Length - 1] != '\\'))
                {
                    apostrof = false;
                    probleme.Add(new Problema(i + 1, TipProblema.Eroare, "inchide apostroful", "RegulaGhilimele"));
                }
            }

            if(backtick)
            {
                probleme.Add(new Problema(linieBacktick, TipProblema.Eroare, "inchide backtick-ul", "RegulaGhilimele"));
            }

            return probleme;
        }

        public static List<Problema> VerificaParanteze(string cod)
        {
            List<Problema> probleme = new List<Problema>();

            string[] linii = cod.Split('\n');

            List<char> parantezeDeschise = new List<char>();
            List<int> liniiDeschidere = new List<int>();
            bool backtick = false;

            for (int i = 0; i < linii.Length; i++)
            {
                string linie = linii[i];
                bool ghilimele = false;
                bool apostrof = false;

                for (int j = 0; j < linie.Length; j++)
                {
                    if (linie[j] == '\\' && (ghilimele || apostrof || backtick))
                    {
                        j++;
                        continue;
                    }

                    if (linie[j] == '"' && apostrof == false && backtick == false)
                    {
                        ghilimele = !ghilimele;
                        continue;
                    }

                    if (linie[j] == '\'' && ghilimele == false && backtick == false)
                    {
                        apostrof = !apostrof;
                        continue;
                    }

                    if (linie[j] == '`' && ghilimele == false && apostrof == false)
                    {
                        backtick = !backtick;
                        continue;
                    }

                    if (ghilimele || apostrof || backtick)
                    {
                        continue;
                    }

                    if (linie[j] == '(' || linie[j] == '{' || linie[j] == '[')
                    {
                        parantezeDeschise.Add(linie[j]);
                        liniiDeschidere.Add(i + 1);
                        continue;
                    }

                    if (linie[j] != ')' && linie[j] != '}' && linie[j] != ']')
                    {
                        continue;
                    }

                    char pereche = ' ';
                    if (linie[j] == ')')
                    {
                        pereche = '(';
                    }
                    else if (linie[j] == '}')
                    {
                        pereche = '{';
                    }
                    else
                    {
                        pereche = '[';
                    }

                    if (parantezeDeschise.Count == 0)
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Eroare, $"paranteza {linie[j]} inchisa fara sa fie deschisa", "RegulaParanteze"));
                        continue;
                    }

                    char ultimaDeschisa = parantezeDeschise[parantezeDeschise.Count - 1];

                    if (ultimaDeschisa != pereche)
                    {
                        probleme.Add(new Problema(i + 1, TipProblema.Eroare, $"s-a deschis {ultimaDeschisa} dar s-a inchis {linie[j]}", "RegulaParanteze"));
                    }

                    parantezeDeschise.RemoveAt(parantezeDeschise.Count - 1);
                    liniiDeschidere.RemoveAt(liniiDeschidere.Count - 1);
                }
            }

            for (int k = 0; k < parantezeDeschise.Count; k++)
            {
                probleme.Add(new Problema(liniiDeschidere[k], TipProblema.Eroare, $"paranteza {parantezeDeschise[k]} nu este inchisa", "RegulaParanteze"));
            }

            return probleme;
        }

        public static string ScoateComentariile(string cod)
        {
            char[] caractere = cod.ToCharArray();

            bool ghilimele = false;
            bool apostrof = false;
            bool backtick = false;
            bool comentariuLinie = false;
            bool comentariuBloc = false;

            for (int i = 0; i < caractere.Length; i++)
            {
                char caracter = caractere[i];

                if (comentariuLinie)
                {
                    if (caracter == '\n')
                    {
                        comentariuLinie = false;
                    }
                    else
                    {
                        caractere[i] = ' ';
                    }
                    continue;
                }

                if (comentariuBloc)
                {
                    if (caracter == '*' && i + 1 < caractere.Length && caractere[i + 1] == '/')
                    {
                        caractere[i] = ' ';
                        caractere[i + 1] = ' ';
                        comentariuBloc = false;
                        i++;
                    }
                    else if (caracter != '\n')
                    {
                        caractere[i] = ' ';
                    }
                    continue;
                }

                if (caracter == '\n')
                {
                    ghilimele=false;
                    apostrof=false;
                    continue;
                }

                if(caracter == '\\' && (ghilimele ||  apostrof || backtick))
                {
                    i++;
                    continue;
                }

                if (caracter == '"' && apostrof == false && backtick == false)
                {
                    ghilimele = !ghilimele;
                    continue;
                }

                if (caracter == '\'' && ghilimele == false && backtick == false)
                {
                    apostrof = !apostrof;
                    continue;
                }

                if (caracter == '`' && ghilimele == false && apostrof == false)
                {
                    backtick = !backtick;
                    continue;
                }

                if (ghilimele || apostrof || backtick)
                {
                    continue;
                }

                if(caracter =='/' && i+1 < caractere.Length && caractere[i+1] =='/')
                {
                    comentariuLinie = true;
                    caractere[i] = ' ';
                    caractere[i + 1] = ' ';
                    i++;
                    continue;
                }

                if (caracter == '/' && i+1 < caractere.Length && caractere[i+1] == '*')
                {
                    comentariuBloc = true;
                    caractere[i] = ' ';
                    caractere[i + 1] = ' ';
                    i++;
                }

            }

            return new string(caractere);
        }

        public static string ScoateSirurile(string cod)
        {
            char[] caractere = cod.ToCharArray();

            bool ghilimele = false;
            bool apostrof = false;
            bool backtick = false;

            for (int i = 0; i < caractere.Length; i++)
            {
                char caracter = caractere[i];

                if (caracter == '\n')
                {
                    ghilimele = false;
                    apostrof = false;
                    continue;
                }

                if (caracter == '\\' && (ghilimele || apostrof || backtick))
                {
                    caractere[i] = ' ';
                    if (i + 1 < caractere.Length && caractere[i + 1] != '\n')
                    {
                        caractere[i + 1] = ' ';
                    }
                    i++;
                    continue;
                }

                if (caracter == '"' && apostrof == false && backtick == false)
                {
                    ghilimele = !ghilimele;
                    caractere[i] = ' ';
                    continue;
                }

                if (caracter == '\'' && ghilimele == false && backtick == false)
                {
                    apostrof = !apostrof;
                    caractere[i] = ' ';
                    continue;
                }

                if (caracter == '`' && ghilimele == false && apostrof == false)
                {
                    backtick = !backtick;
                    caractere[i] = ' ';
                    continue;
                }

                if (ghilimele || apostrof || backtick)
                {
                    caractere[i] = ' ';
                }
            }

            return new string(caractere);
        }
    }
}
