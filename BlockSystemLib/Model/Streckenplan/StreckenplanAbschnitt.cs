using BlockSystemLib.Model.Location;

namespace BlockSystemLib.Model.Streckenplan
{
    public class StreckenplanAbschnitt
    {
        public required Haltestelle Ziel { get; set; }
        public StreckenplanAbschnitt? NächsterAbschnitt { get; set; }

    }
}
