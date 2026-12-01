using BlockSystemLib.Model.Block;
using BlockSystemLib.Model;

namespace BlockSystemLib.Factories
{
    public class ExampleStreckenFactory
    {
        public static Haltestelle OstBahnhof;
        public static Haltestelle Gueterbahnhof;
        public static Haltestelle WestBahnhof;
        public static Haltestelle Haltestelle1;


        private static BlockSegment CreateBlockSegment(string name)
        {
            return new BlockSegment() { Name = name };
        }
       

        public static BlockSegment CreateExampleStrecke3in1()
        {

            WestBahnhof = new Haltestelle(Constants.LOCATION_NAMES.WESTBAHNHOF, 3);

            var strecke1 = CreateBlockSegment("Strecke1");
            WestBahnhof.ConnectZu(strecke1);

            var weiche3 = CreateBlockSegment("weiche3");
            Connect(strecke1, weiche3);

            Haltestelle1 = new Haltestelle(Constants.LOCATION_NAMES.HALTESTELLE_1, 2);

            Haltestelle1.ConnectVon(weiche3);

            var weiche5 = new BlockSegment() { Name = "weiche5" };
            Haltestelle1.ConnectZu(weiche5);

            //weiche5.Train = new Model.Train.Train() { CurrentBlockSegment = weiche5, Name = "Blocker", Richtung = new BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.STOP } };

            var gerade6 = new BlockSegment() { Name = "gerade6" };
            Connect(weiche5, gerade6);

            var Haltestelle2 = new Haltestelle(Constants.LOCATION_NAMES.HALTESTELLE_2, 2);
            Haltestelle2.ConnectVon(gerade6);

            var strecke2 = CreateBlockSegment("Strecke2");
            Haltestelle2.ConnectZu(strecke2);

            var Strecke3 = new Strecke("Strecke3", 3) { };

            Strecke3.ConnectVon(strecke2);

            var gleisVorfeld = new BlockSegment() { Name = "gleisVorfeld OB" };
            Strecke3.ConnectZu(gleisVorfeld);

            var obGl3 = CreateBlockSegment("ob_Gleis3");
            OstBahnhof = new Haltestelle(Constants.LOCATION_NAMES.OSTBAHNHOF, 3);

            OstBahnhof.ConnectVon(gleisVorfeld);

            var gleisVorfeldGB = new BlockSegment() { Name = "gleisVorfeld GB" };
            Connect(strecke2, gleisVorfeldGB);

            Gueterbahnhof = new Haltestelle(Constants.LOCATION_NAMES.OSTBAHNHOF, 2)
            {
                BlockSegments = new List<BlockSegment>() { CreateBlockSegment("gb_Gleis1"), CreateBlockSegment("gb_Gleis2") }
            };

            Gueterbahnhof.ConnectVon(gleisVorfeldGB);

            return WestBahnhof.BlockSegments[0];
        }

        private static void Connect(BlockSegment von, BlockSegment zu)
        {
            von.BlocksNext.Add(zu);
            zu.BlocksPrevious.Add(von);
        }

       
    }
}
