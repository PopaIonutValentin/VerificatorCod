using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace VerificatorCod.Library
{
    public class ManagerIstoric
    {
        public static void Salveaza(List<Verificare> istoric, string cale)
        {
            string json = JsonConvert.SerializeObject(istoric, Formatting.Indented, new StringEnumConverter());
            File.WriteAllText(cale, json);
        }

        public static List<Verificare> Incarca(string cale)
        {
            if (!File.Exists(cale))
            {
                return new List<Verificare>();
            }

            string json = File.ReadAllText(cale);
            List<Verificare>? rezultat = JsonConvert.DeserializeObject<List<Verificare>>(json);
            return rezultat ?? new List<Verificare>();
        }
    }
}
