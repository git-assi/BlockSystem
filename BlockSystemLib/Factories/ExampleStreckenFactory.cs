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

            var block1 = CreateBlockSegment("Block1");
            WestBahnhof.ConnectZu(block1);

            var weiche3 = CreateBlockSegment("Weiche3");
            Connect(block1, weiche3);

            Haltestelle1 = new Haltestelle(Constants.LOCATION_NAMES.HALTESTELLE_1, 2);
            Haltestelle1.ConnectVon(weiche3);

            var weiche5 = new BlockSegment() { Name = "weiche5" };
            Haltestelle1.ConnectZu(weiche5);
            
            var block6 = new BlockSegment() { Name = "Block6" };
            Connect(weiche5, block6);

            var Haltestelle2 = new Haltestelle(Constants.LOCATION_NAMES.HALTESTELLE_2, 2);
            Haltestelle2.ConnectVon(block6);

            var block2 = CreateBlockSegment("Block2");
            Haltestelle2.ConnectZu(block2);

            var Strecke3 = new Strecke("Strecke3", 3);
            Strecke3.ConnectVon(block2);

            var gleisVorfeld = new BlockSegment() { Name = "GleisVorfeld OB" };
            Strecke3.ConnectZu(gleisVorfeld);

            OstBahnhof = new Haltestelle(Constants.LOCATION_NAMES.OSTBAHNHOF, 3);
            OstBahnhof.ConnectVon(gleisVorfeld);

            var gleisVorfeldGB = new BlockSegment() { Name = "GleisVorfeld GB" };
            Connect(block2, gleisVorfeldGB);

            Gueterbahnhof = new Haltestelle(Constants.LOCATION_NAMES.OSTBAHNHOF, 2);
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
