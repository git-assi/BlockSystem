


using BlockSystemLib.Model.Train;

namespace BlockSystemLib.Model
{
    public class TrainCollection
    {
        public int TrainCount { get; private set; } = 0;
        private List<Train.TrainViewModel> _allTrains = new();

        // Event deklarieren
        public event EventHandler<TrainChangedEventArgs>? TrainAdded;
        public event EventHandler<TrainChangedEventArgs>? TrainRemoved;

        public void Add(Train.TrainViewModel train)
        {
            TrainCount++;
            _allTrains.Add(train);
            OnTrainAdded(train);
        }

        private IEnumerable<Train.TrainViewModel> NewTrains()
        {
            var result = _allTrains.Where(t => !t.Arrived && t.IsNew);
            if (result.Any())
            {
                result = result.OrderByDescending(t => t.Prio);
            }
            return result;
        }

        private IEnumerable<Train.TrainViewModel> ArrviedTrains()
        {
            var result = _allTrains.Where(t => t.Arrived && !t.HasStopped);
            if (result.Any())
            {
                result = result.OrderByDescending(t => t.Prio);
            }
            return result;
        }

        private IEnumerable<Train.TrainViewModel> RollingTrains()
        {
            var result = _allTrains.Where(t => !t.Arrived && !t.HasStopped);
            if (result.Any())
            {
                result = result.OrderByDescending(t => t.Prio);
            }
            return result;
        }

        // Methode zum Auslösen des Events
        protected virtual void OnTrainAdded(Train.TrainViewModel train)
        {
            TrainAdded?.Invoke(this, new TrainChangedEventArgs(train));
        }

        protected virtual void OnTrainRemoved(Train.TrainViewModel train)
        {
            TrainRemoved?.Invoke(this, new TrainChangedEventArgs(train));
        }

        public void Remove(TrainViewModel train)
        {
            train.CurrentBlockSegment.Train = null;
            _allTrains.Remove(train);
            OnTrainRemoved(train);
        }

        private static void OrientAllTrains(TrainCollection trainCollection)
        {
            foreach (var train in trainCollection.NewTrains())
            {
                train.FindRichtung();
            }
        }

        private static void RemoveAllStoppedTrains(TrainCollection trainCollection)
        {
            foreach (var train in trainCollection.ArrviedTrains())
            {
                if (train.SetDestinationReached() == BewegungsRichtungTyp.STOP)
                {
                    trainCollection.Remove(train);
                }

            }
        }

        private static void MoveAllRunningTrains(TrainCollection trainCollection)
        {
            foreach (var train in trainCollection.RollingTrains().OrderByDescending(t => t.CanTMoveCounter))
            {
                train.Move();

                if (train.IsStuck)
                {
                    if (train.IsInStartLocation)
                    {
                        trainCollection.Remove(train);
                        foreach (var atrain in trainCollection.RollingTrains())
                        {
                            atrain.ResetStuck();
                        }
                        break;
                    }
                }
            }
        }

        public static void Tick(TrainCollection trainCollection)
        {
            OrientAllTrains(trainCollection);
            RemoveAllStoppedTrains(trainCollection);
            MoveAllRunningTrains(trainCollection);
        }
    }

    // EventArgs-Klasse für zusätzliche Informationen
    public class TrainChangedEventArgs : EventArgs
    {
        public Train.TrainViewModel Train { get; }

        public TrainChangedEventArgs(Train.TrainViewModel train)
        {
            Train = train;
        }
    }

}
