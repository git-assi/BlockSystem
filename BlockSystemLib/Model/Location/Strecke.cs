using BlockSystemLib.Model.Block;


namespace BlockSystemLib.Model.Location
{
    public class Strecke : Location
    {
        public BlockSegment Ausfahrt {  get  { return BlockSegments.Last();  }  }

        public BlockSegment Einfahrt { get { return BlockSegments.First(); } }

        public Strecke(string nameStrecke, int length) : base(nameStrecke)
        {

            for (int i = 0; i < length; i++)
            {
                var newBlock = new BlockSegment() { Name = $"{nameStrecke}.{i + 1.ToString()}" };
                if (base.BlockSegments.Any())
                {
                    var oldBlock = BlockSegments.Last();
                    oldBlock.BlocksNext.Add(newBlock);
                    newBlock.BlocksPrevious.Add(oldBlock);
                }
                base.BlockSegments.Add(newBlock);
            }
        }

    }
}
