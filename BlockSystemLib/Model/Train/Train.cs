using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Streckenplan;

namespace BlockSystemLib.Model.Train
{
    public class Train
    {
        public required string Name { get; set; } = string.Empty;

        public int Prio { get; set; } = 0;

        public Haltestelle? StartLocation { get; internal set; }
        
        public required StreckenplanAbschnitt Streckenplan;

        public BewegungsRichtung Richtung { get; set; } = new BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.UNBEKANNT };

        public required BlockSegment CurrentBlockSegment { get; set; }
        
    }


}
