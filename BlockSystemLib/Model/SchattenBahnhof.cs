
using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Train;
using System.Diagnostics;

namespace BlockSystemLib.Model
{
    public class SchattenBahnhof : Haltestelle
    {
        public SchattenBahnhof() : base(Constants.LOCATIONS.SCHATTENBAHNHOF,0)
        {

        }

        public TrainViewModel CreateTrain(string name, Haltestelle zielLocation, Haltestelle startLocation)
        {
            return CreateTrain(name, new StreckenplanAbschnitt() { Ziel = zielLocation }, startLocation, 1);
        }

        public TrainViewModel CreateTrain(string name, StreckenplanAbschnitt streckenplan, Haltestelle startLocation, int prio)
        {
            BlockSegment gleis;
            if (!BlockSegments.Any(bs => bs.IstFrei))
            {
                gleis = new() { Name = $"sb_gleis{base.BlockSegments.Count + 1}" };
                base.BlockSegments.Add(gleis);
            }

            gleis = BlockSegments.First(bs => bs.IstFrei);
            gleis.BlocksNext.Clear();
            gleis.BlocksNext.Add(startLocation.BlockSegments.First());

            gleis.Train = new()
            {
                Prio = prio,
                CurrentBlockSegment = gleis,
                Name = name,                
                StartLocation = startLocation,
                Streckenplan = streckenplan,
                Richtung = new BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.VORWÄRTS }
            };

            var tVM = new TrainViewModel(gleis.Train);
            
            Debug.WriteLine($"Added {name} Startlocation: {startLocation.Name} to Schattenbahnhof {gleis.Name}");
            
            return tVM;
        }

        public bool ExitSchattenBahnhof(Train.Train train, BlockSegment nextBlock)
        {
            if (!nextBlock.IstFrei)
            {
                Debug.WriteLine($"{nextBlock.Name} ist gesperrt");
                return false;
            }

            TrainController.Leave(train.CurrentBlockSegment);
            TrainController.Enter(train, nextBlock);

            //Richtung zurücksetzen, wir iwssen nicht wie es weitergeht
            train.Richtung.RichtungTyp = BewegungsRichtungTyp.UNBEKANNT;

            return true;
        }

        

        public IEnumerable<Train.Train> Trains() => BlockSegments.Where(bs => !bs.IstFrei).Select(t => t.Train).OrderByDescending(t => t.Prio);
    }
}
