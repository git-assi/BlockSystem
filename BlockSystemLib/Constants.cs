namespace BlockSystemLib.Constants
{
    public class BLOCK_TYPES
    {
        public const string ENDE = "Ende";
        public const string START = "Start";
        public const string WEICHE = "Weiche";
        public const string WEICHE2 = "Weiche2";
        public const string Gerade = "Gerade";
    }

    public class LocationName
    {
        public required string Bezeichnung { get; set; }
        public required string Kurz { get; set; }
    }

    public static class LOCATIONS
    {
        public static LocationName HALTESTELLE_1 = new LocationName() { Bezeichnung = "Haltestelle 1", Kurz = "H1" };
        public static LocationName HALTESTELLE_2 = new LocationName() { Bezeichnung = "Haltestelle 2", Kurz = "H2" };
        public static LocationName WESTBAHNHOF = new LocationName() { Bezeichnung = "Westbahnhof", Kurz = "WB" };
        public static LocationName OSTBAHNHOF = new LocationName() { Bezeichnung = "Ostbahnhof", Kurz = "OB" };
        public static LocationName GUETERBAHNHOF = new LocationName() { Bezeichnung = "Güterbahnhof", Kurz = "GB" };
        public static LocationName HAFEN = new LocationName() { Bezeichnung = "Hafen", Kurz = "HAF" };
        public static LocationName SCHATTENBAHNHOF = new LocationName() { Bezeichnung = "SchattenBahnhof", Kurz = "SB" };
    }

}
