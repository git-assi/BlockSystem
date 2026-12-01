using BlockSystemLib.Model.Block;
using System.Xml.Linq;

namespace BlockSystemLib.Model
{
    public class Strecke : Location
    {
        public Strecke(string nameStrecke, int length) : base(nameStrecke)
        {

            for (int i = 0; i < length; i++)
            {
                var newBlock = new BlockSegment() { Name = $"{nameStrecke}.{i+1.ToString()}" };
                if (base.BlockSegments.Any())
                {
                    var oldBlock = BlockSegments.Last();
                    oldBlock.BlocksNext.Add(newBlock);
                    newBlock.BlocksPrevious.Add(oldBlock);
                }
                base.BlockSegments.Add(newBlock);
            }
        }

        public void ConnectVon(BlockSegment von)
        {
            var first = this.BlockSegments.First();
            first.BlocksPrevious.Add(von);
            von.BlocksNext.Add(first);
        }

        public void ConnectZu(BlockSegment zu)
        {
            var last = this.BlockSegments.Last();
            last.BlocksNext.Add(zu);
            zu.BlocksPrevious.Add(last);
        }
    }

    public abstract class Location
    {
        public string Name { get; set; }
        public Location(string name)
        {
            Name = name;
        }
        public List<BlockSegment> BlockSegments { get; set; } = new List<BlockSegment>();
    }

    public class Haltestelle : Location
    {

        public Haltestelle(string nameHaltestelle, int width) : base(nameHaltestelle)
        {
            for (int i = 0; i < width; i++)
            {
                BlockSegments.Add(new BlockSegment() { Name = $"{nameHaltestelle}.{i+1.ToString()}" });                
            }
        }

        public void ConnectZu(BlockSegment zu)
        {
            zu.BlocksPrevious.AddRange(this.BlockSegments);
            foreach (BlockSegment v in this.BlockSegments)
            {
                v.BlocksNext.Add(zu);
            }
        }

        public void ConnectVon(BlockSegment von)
        {
            von.BlocksNext.AddRange(this.BlockSegments);
            foreach (BlockSegment v in this.BlockSegments)
            {
                v.BlocksPrevious.Add(von);
            }
        }

    }
}
