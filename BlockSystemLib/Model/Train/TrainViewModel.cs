using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;

namespace BlockSystemLib.Model.Train
{
    public class TrainViewModel
    {
        private TrainController _trainController;

        private Train _train;
        public TrainViewModel(Train train)
        {
            _train = train;
            _trainController = new TrainController();
        }

        public int Prio
        {
            get
            {
                return _train.Prio;
            }
        }

        public Haltestelle NächsterHalt
        {
            get
            {
                return _train.Streckenplan.Ziel;
            }
        }

        public int CanTMoveCounter { get; private set; } = 0;

        public bool Arrived => NächsterHalt == null || NächsterHalt.BlockSegments.Contains(_train.CurrentBlockSegment);

        public bool HasStopped => _train.Richtung.RichtungTyp == BewegungsRichtungTyp.STOP;
        public bool IsNew => _train.Richtung.RichtungTyp == BewegungsRichtungTyp.UNBEKANNT;

        public void AddZwischenStop(StreckenplanAbschnitt neueHaltestelle)
        {
            neueHaltestelle.NächsterAbschnitt = _train.Streckenplan.NächsterAbschnitt;
            _train.Streckenplan.NächsterAbschnitt = neueHaltestelle;
        }

        public int SetDestinationReached()
        {
            if (_train.Streckenplan.NächsterAbschnitt == null)
            {
                _train.Richtung.RichtungTyp = BewegungsRichtungTyp.STOP;
            }
            else
            {

                //neu Orientieren
                _train.Richtung.RichtungTyp = BewegungsRichtungTyp.UNBEKANNT;
                _train.Streckenplan = _train.Streckenplan.NächsterAbschnitt;

            }

            return _train.Richtung.RichtungTyp;
        }

        public void FindRichtung()
        {
            _train.Richtung.RichtungTyp = _trainController.FindRichtung(NächsterHalt, _train.CurrentBlockSegment);
        }

        public void Move()
        {
            foreach (var possibleNextBlock in _trainController.GetNextPossibleBlocks(_train.Richtung.RichtungTyp, CurrentBlockSegment))
            {
                if (_trainController.FindWay(NächsterHalt, possibleNextBlock, _train.Richtung.RichtungTyp))
                {
                    if (_trainController.MoveToBlock(_train, possibleNextBlock))
                    {
                        CanTMoveCounter = 0;
                        break;
                    }
                }
                else
                {
                    CanTMoveCounter += 1;
                }
            }
        }

        public BlockSegment CurrentBlockSegment
        {
            get
            {
                return _train.CurrentBlockSegment;
            }
            set
            {
                _train.CurrentBlockSegment = value;
            }
        }

        public string Name
        {
            get
            {
                return $"{_train.Name} {_train.Prio}";
            }
        }

        public bool IsStuck
        {
            get
            {
                return CanTMoveCounter > 3;
            }
        }

        public void ResetStuck()
        {
            CanTMoveCounter = 0;
        }
}

}
