using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Location.Haltestellen;

namespace BlockSystemLib.Factories
{
    public static class ExampleStreckenFactory
    {
        public static Haltestelle OstBahnhof;
        public static Haltestelle Gueterbahnhof;
        public static Haltestelle WestBahnhof;
        public static Haltestelle Haltestelle1;


        public static void CreateExampleStrecke3in1()
        {
            WestBahnhof = new Hauptbahnhof(Constants.LOCATIONS.WESTBAHNHOF);
            Haltestelle1 = new DurchgangsBahnhof(Constants.LOCATIONS.HALTESTELLE_1);
            Gueterbahnhof = new Gueterbahnhof(Constants.LOCATIONS.GUETERBAHNHOF);
            var Haltestelle3 = new DurchgangsBahnhofMitAbstellgleis(Constants.LOCATIONS.HALTESTELLE_2);
            var Haltestelle2 = new DurchgangsBahnhof(Constants.LOCATIONS.HALTESTELLE_2);
            OstBahnhof = new Hauptbahnhof(Constants.LOCATIONS.OSTBAHNHOF);
            //var ende = new Ende(new Constants.LocationName() { Bezeichnung = "Ende", Kurz = "nil"});

            //VerbindeHaltestellen(WestBahnhof, ende, 1);
            //VerbindeHaltestellen(WestBahnhof, Haltestelle3, 4);
            //VerbindeHaltestellen(Haltestelle3, OstBahnhof , 4);

            //VerbindeHaltestellen(WestBahnhof, OstBahnhof, 11);
            VerbindeHaltestellen(WestBahnhof, Haltestelle1, 1);
            //VerbindeHaltestellen(WestBahnhof, OstBahnhof, 11);
            
            VerbindeHaltestellen(Haltestelle1, Haltestelle2, 1);
            VerbindeHaltestellen(Haltestelle2, OstBahnhof, 3);
            VerbindeHaltestellen(Haltestelle2, Gueterbahnhof, 1);
        }

        private static void VerbindeHaltestellen(Haltestelle haltestelleZu, Haltestelle haltestelleVon, int length)
        {
            var strecke = new Strecke($"{haltestelleZu.Kurzname} -> {haltestelleVon.Kurzname}", length);
            haltestelleZu.ConnectZu(strecke);
            haltestelleVon.ConnectVon(strecke);
        }
    }
}
