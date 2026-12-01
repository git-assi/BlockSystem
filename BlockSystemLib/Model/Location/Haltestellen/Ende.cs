using BlockSystemLib.Constants;
using BlockSystemLib.Model.Block;


namespace BlockSystemLib.Model.Location.Haltestellen
{
    public class Ende : Haltestelle
    {
        public Ende(LocationName name) : base(name, 1, 0)
        {
        }
        private BlockSegment _endOfAllThings = new BlockSegment() { Name = "NIL" };

        public override BlockSegment Einfahrt
        {
            get
            {
                return _endOfAllThings;
            }
        }

        public override BlockSegment Ausfahrt
        {
            get
            {
                return _endOfAllThings;
            }
        }

        public override void ConnectVon(Strecke von)
        {
            
        }

        public override void ConnectZu(Strecke zu)
        {
            
        }
    }
}

