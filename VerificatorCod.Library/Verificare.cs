using System;
using System.Collections.Generic;
using System.Text;

namespace VerificatorCod.Library
{
    public class Verificare
    {
        public DateTime Data { get; set; }

        public string Cod { get; set; }

        public List<Problema> Probleme { get; set; }


        public Verificare(DateTime data, string cod, List<Problema> probleme)
        {
            Data = data;
            Cod = cod;
            Probleme = probleme;
        }
    }
}


