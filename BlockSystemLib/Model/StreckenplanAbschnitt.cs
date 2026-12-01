using BlockSystemLib.Model.Location;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockSystemLib.Model
{
    public class StreckenplanAbschnitt
    {
        public required Haltestelle Ziel { get; set; }
        public StreckenplanAbschnitt? NächsterAbschnitt { get; set; }

    }
}
