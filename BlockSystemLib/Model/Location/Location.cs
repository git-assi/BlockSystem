using BlockSystemLib.Model.Block;

namespace BlockSystemLib.Model.Location
{
    public abstract class Location
    {
        public string Name { get; set; }
        public Location(string name)
        {
            Name = name;
        }
        public List<BlockSegment> BlockSegments { get; set; } = new List<BlockSegment>();
    }
}
