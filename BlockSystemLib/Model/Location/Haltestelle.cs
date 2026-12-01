using BlockSystemLib.Constants;
using BlockSystemLib.Model.Block;

namespace BlockSystemLib.Model.Location
{
    public class Haltestelle : Location
    {
        public string Kurzname { get { return _kurzname; } }
        private string _kurzname = string.Empty;
        public virtual BlockSegment? Einfahrt { get; private set; }

        public virtual BlockSegment? Ausfahrt { get; private set; }

        public Haltestelle(LocationName name, int gleise, int anzahlAbstellgleise = 0) : base(name.Bezeichnung)
        {
            _kurzname = name.Kurz;
            InitGleise(gleise, anzahlAbstellgleise);
        }

        private void InitGleise(int gleise, int anzahlAbstellgleise)
        {
            for (int i = 0; i < gleise; i++)
            {
                bool abstell = gleise - i > anzahlAbstellgleise;
                string nameGleis = Kurzname + " " + (abstell ? "Gleis" : "Abstell");
                var neuesGleis = new BlockSegment() { Name = $"{nameGleis}.{(i + 1)}" };
                BlockSegments.Add(neuesGleis);
            }
        }

        public virtual void ConnectVon(Strecke von)
        {
            if (Einfahrt == null)
            {
                Einfahrt = new BlockSegment() { Name = $"{Kurzname} Einfahrvorfeld" };
                foreach (BlockSegment v in this.BlockSegments)
                {
                    v.BlocksPrevious.Add(Einfahrt);
                    Einfahrt.BlocksNext.Add(v);
                }
            }

            Einfahrt.BlocksPrevious.Add(von.Ausfahrt);
            von.Ausfahrt.BlocksNext.Add(this.Einfahrt);
        }
       
        public virtual void ConnectZu(Strecke zu)
        {
            if (Ausfahrt == null)
            {
                Ausfahrt = new BlockSegment() { Name = $"{Kurzname} Ausfahrvorfeld" };
                foreach (BlockSegment aktGleis in this.BlockSegments)
                {
                    if (aktGleis.Name.Contains("Gleis"))
                    {
                        aktGleis.BlocksNext.Add(Ausfahrt);
                        Ausfahrt.BlocksPrevious.Add(aktGleis);
                    }
                }
            }

            Ausfahrt.BlocksNext.Add(zu.Einfahrt);
            zu.Einfahrt.BlocksPrevious.Add(Ausfahrt);
        }
    }
}
