using System;

namespace KAVEZO
{
    class Kavek
    {
        public string nev { get; private set; }
        public string tipus { get; private set; }
        public string eredet { get; private set; }
        public string porkoles { get; private set; }
        public int intenzitas { get; private set; }
        public int savassag { get; private set; }
        public int edesseg { get; private set; }
        public int keseruseg { get; private set; }
        public string[] izjegyek { get; private set; }
        public int ar { get; private set; }
        public int tejes { get; private set; }
        public int koffeinmentes { get; private set; }
        public int elerheto { get; private set; }

        public Kavek(string beolv)
        {
            string[] sor = beolv.Split(";");
            nev = sor[0];
            tipus = sor[1];
            eredet = sor[2];
            porkoles = sor[3];
            intenzitas = Convert.ToInt32(sor[4]);
            savassag = Convert.ToInt32(sor[5]);
            edesseg = Convert.ToInt32(sor[6]);
            keseruseg = Convert.ToInt32(sor[7]);
            izjegyek = sor[8].Split(",");
            ar = Convert.ToInt32(sor[9]);
            tejes = Convert.ToInt32(sor[10]);
            koffeinmentes = Convert.ToInt32(sor[11]);
            elerheto = Convert.ToInt32(sor[12]);
        }

        public string Leiras => $"{nev} ({tipus}), eredet: {eredet}, pörkölés: {porkoles}, " +
                                $"intenzitás: {intenzitas}, savasság: {savassag}, édesség: {edesseg}, keserűség: {keseruseg}, " +
                                $"ízjegyek: {string.Join(", ", izjegyek)}, ár: {ar} Ft, " +
                                $"{(tejes == 1 ? "tejes" : "tej nélkül")}, {(koffeinmentes == 1 ? "koffeinmentes" : "koffeines")}, " +
                                $"{(elerheto == 1 ? "elérhető" : "nem elérhető")}";

        // az ablakos változat listája ezt jeleníti meg
        public override string ToString()
        {
            return $"{nev} ({tipus}) - {ar} Ft";
        }

        public void ArModositas(int ujAr)
        {
            ar = ujAr;
        }
    }
}
