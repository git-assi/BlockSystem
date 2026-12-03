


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

        public IEnumerable<Train.TrainViewModel> NewTrains()
        {
            var result = _allTrains.Where(t => !t.Arrived && t.IsNew);
            if (result.Any())
            {
                result = result.OrderByDescending(t => t.Prio);
            }
            return result;
        }

        public IEnumerable<Train.TrainViewModel> ArrviedTrains()
        {
            var result = _allTrains.Where(t => t.Arrived && !t.HasStopped);
            if (result.Any())
            {
                result = result.OrderByDescending(t => t.Prio);
            }
            return result;
        }

        public IEnumerable<Train.TrainViewModel> RollingTrains()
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
