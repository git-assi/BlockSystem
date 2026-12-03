
using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Streckenplan;
using BlockSystemLib.Model.Train;
using System.Diagnostics;

namespace BlockSystemLib.Model
{
    public class SchattenBahnhof : Haltestelle
    {
        public SchattenBahnhof() : base(Constants.LOCATIONS.SCHATTENBAHNHOF, 0)
        {

        }

        public static void ErzeugeZug(StreckenplanAbschnitt streckenplan, string name, SchattenBahnhof schattenBahnhof, TrainCollection trainCollection)
        {
            int prio = Random.Shared.Next(1, 101);
            ErzeugeZug(streckenplan, name, schattenBahnhof, trainCollection, prio);
        }

        public static void ErzeugeZug(StreckenplanAbschnitt streckenplan, string name, SchattenBahnhof schattenBahnhof, TrainCollection trainCollection, int prio)
        {
            string zugName = $"{name} {trainCollection.TrainCount} {prio}";
            var train = schattenBahnhof.CreateTrain(zugName, streckenplan, prio);
            trainCollection.Add(train);
        }

        public static void InsertTrainFromSchattenBahnhof(SchattenBahnhof schattenBahnhof)
        {
            foreach (var train in schattenBahnhof.Trains())
            {
                var freierBlock = train.StartLocation?.BlockSegments.FirstOrDefault(s => s.IstFrei);

                if (freierBlock != null)
                {
                    schattenBahnhof.ExitSchattenBahnhof(train, freierBlock);
                }
            }
        }

        public TrainViewModel CreateTrain(string name, StreckenplanAbschnitt streckenplan, int prio)
        {
            BlockSegment gleis;
            if (!BlockSegments.Any(bs => bs.IstFrei))
            {
                gleis = new() { Name = $"sb_gleis{base.BlockSegments.Count + 1}" };
                base.BlockSegments.Add(gleis);
            }

            gleis = BlockSegments.First(bs => bs.IstFrei);
            gleis.BlocksNext.Clear();
            gleis.BlocksNext.Add(streckenplan.Ziel.BlockSegments.First());

            gleis.Train = new()
            {
                Prio = prio,
                CurrentBlockSegment = gleis,
                Name = name,
                StartLocation = streckenplan.Ziel,
                Streckenplan = streckenplan,
                Richtung = new BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.VORWÄRTS }
            };

            return new TrainViewModel(gleis.Train);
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

        public IEnumerable<Train.Train> Trains()
        {
            return BlockSegments?
                .Where(bs => !bs.IstFrei && bs.Train != null)
                .Select(bs => bs.Train!)
                .OrderByDescending(t => t.Prio)
                ?? Enumerable.Empty<Train.Train>();
        }
    }
}
