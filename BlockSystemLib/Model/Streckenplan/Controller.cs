using BlockSystemLib.Model.Location;

namespace BlockSystemLib.Model.Streckenplan
{
    public static class StreckenplanController
    {        
        public static StreckenplanAbschnitt ErstelleStreckenplan(bool kreisVerkehr, params Haltestelle[] ziele)
        {
            var abschnitte = ziele
                .Select(ziel => new StreckenplanAbschnitt
                {
                    Ziel = ziel
                })
                .ToList();

            for (int i = 0; i < abschnitte.Count - 1; i++)
            {
                abschnitte[i].NächsterAbschnitt = abschnitte[i + 1];
            }

            if (kreisVerkehr) // Kreis schließen
            {
                abschnitte[^1].NächsterAbschnitt = abschnitte[0];
            }
            return abschnitte[0];
        }
    }
}
