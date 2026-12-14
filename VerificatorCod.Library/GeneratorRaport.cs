using System;
using System.Collections.Generic;
using System.Text;

namespace VerificatorCod.Library
{
    public class GeneratorRaport
    {
        public static string GenereazaRaport(List<Verificare> istoric, DateTime dataInceput, DateTime dataSfarsit)
        {
            string raport = "";
            raport += "RAPORT VERIFICATOR COD JAVASCRIPT\r\n";
            raport += $"Perioada: {dataInceput:dd.MM.yyyy} - {dataSfarsit:dd.MM.yyyy}\r\n\r\n";

            int numarVerificari = 0;

            List<string> numeReguli = new List<string>();
            List<int> numarAparitii = new List<int>();

            foreach (Verificare verificare in istoric)
            {
                if(verificare.Data.Date < dataInceput.Date || verificare.Data.Date > dataSfarsit.Date)
                {
                    continue;
                }

                int numarErori = 0;
                int numarAvertismente = 0;

                foreach(Problema problema in verificare.Probleme)
                {
                    if(problema.Tip == TipProblema.Eroare)
                    {
                        numarErori++;
                    }
                    else
                    {
                        numarAvertismente++;
                    }

                    int pozitie = numeReguli.IndexOf(problema.NumeRegula);
                    if(pozitie == -1)
                    {
                        numeReguli.Add(problema.NumeRegula);
                        numarAparitii.Add(1);
                    }
                    else
                    {
                        numarAparitii[pozitie]++;
                    }
                }

                raport += $"{verificare.Data:dd.MM.yyyy HH:mm} - {numarErori} erori, {numarAvertismente} avertismente\r\n";
                numarVerificari++;
            }

            raport += $"\r\nTotal verificari in perioada: {numarVerificari}\r\n";
            raport += "\r\nProbleme gasite pe reguli:\r\n";

            int pozitieMaxima = -1;

            for (int i = 0; i < numeReguli.Count; i++)
            {
                raport += $"{numeReguli[i]}: {numarAparitii[i]} aparitii\r\n";

                if(pozitieMaxima == -1 || numarAparitii[i] > numarAparitii[pozitieMaxima])
                {
                    pozitieMaxima = i;
                }
            }

            if (pozitieMaxima == -1)
            {
                raport += "Nicio problema in aceasta perioada.\r\n";
            }
            else
            {
                raport += $"\r\nCea mai frecventa problema: {numeReguli[pozitieMaxima]} ({numarAparitii[pozitieMaxima]} aparitii)\r\n";
            }
            return raport;
        }
    }
}
