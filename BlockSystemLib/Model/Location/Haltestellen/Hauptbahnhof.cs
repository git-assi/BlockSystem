using BlockSystemLib.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockSystemLib.Model.Location.Haltestellen
{
    public class Hauptbahnhof : Haltestelle
    {
        public Hauptbahnhof(LocationName name) : base(name, 3, 0)
        {
            
        }
    }
}
