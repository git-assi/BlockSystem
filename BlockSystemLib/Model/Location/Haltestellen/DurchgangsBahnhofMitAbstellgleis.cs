using BlockSystemLib.Constants;

namespace BlockSystemLib.Model.Location.Haltestellen
{
    internal class DurchgangsBahnhofMitAbstellgleis : Haltestelle
    {
        public DurchgangsBahnhofMitAbstellgleis(LocationName name) : base(name, 3, 1)
        {

        }
    }

    internal class DurchgangsBahnhofMitGleisOben : Haltestelle
    {
        public DurchgangsBahnhofMitGleisOben(LocationName name) : base(name, 2)
        {

        }
    }
}
