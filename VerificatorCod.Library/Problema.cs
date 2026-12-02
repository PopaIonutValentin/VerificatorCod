using System;
using System.Collections.Generic;
using System.Text;

namespace VerificatorCod.Library
{
    public class Problema
    {
        public int NumarLinie { get; set; }
        public TipProblema Tip {  get; set; }
        public string Mesaj {  get; set; }
        public string NumeRegula { get; set; }

        public Problema(int numarLinie, TipProblema tip, string mesaj, string numeRegula)
        {
            NumarLinie = numarLinie;
            Tip = tip;
            Mesaj = mesaj;
            NumeRegula = numeRegula;
        }

        public override string ToString()
        {
            return $"Linia {NumarLinie} [{Tip}] {Mesaj} ({NumeRegula})";
        }
    }
}
