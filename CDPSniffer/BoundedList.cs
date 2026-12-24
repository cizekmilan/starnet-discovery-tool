namespace CDPSniffer
{
    using System.Collections.ObjectModel;

    /// <summary>
    /// A list that drops its oldest items when the configured capacity is exceeded.
    /// </summary>
    public sealed class BoundedList<T> : Collection<T>
    {
        private int _maxItemCount = int.MaxValue;

        public BoundedList()
        {
        }

        public BoundedList(int maxItemCount)
        {
            MaxItemCount = maxItemCount;
        }

        public int MaxItemCount
        {
            get => _maxItemCount;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
                _maxItemCount = value;
                TrimToCapacity();
            }
        }

        public void AddRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            foreach (T item in items)
            {
                Add(item);
            }
        }

        protected override void InsertItem(int index, T item)
        {
            base.InsertItem(index, item);
            TrimToCapacity();
        }

        private void TrimToCapacity()
        {
            while (Count > MaxItemCount)
            {
                RemoveAt(0);
            }
        }
    }
}
