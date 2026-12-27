namespace advanced_C01.route;

public class Cache<TKey, TValue>
{
    //q20
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpirationTime { get; set; }
            public bool IsExpired => DateTime.UtcNow > ExpirationTime;
        }

        private readonly Dictionary<TKey, CacheItem> _storage = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            _storage[key] = new CacheItem
            {
                Value = value,
                ExpirationTime = DateTime.UtcNow.Add(duration)
            };
        }

        public TValue Get(TKey key)
        {
            if (_storage.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                    return item.Value;

                _storage.Remove(key);
            }
            return default;
        }

        public bool Remove(TKey key) => _storage.Remove(key);

        public bool Contains(TKey key)
        {
            if (_storage.TryGetValue(key, out CacheItem item))
            {
                if (!item.IsExpired)
                    return true;

                _storage.Remove(key);
            }
            return false;
        }
    

}