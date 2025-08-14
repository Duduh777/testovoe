using System.Collections.Concurrent;

public class AdvertisingStorageService
{
    
    private readonly ConcurrentDictionary<string, List<string>> _locationToAdsMap = new();
    private readonly ReaderWriterLockSlim _lock = new();

    public void UpdateData(Dictionary<string, List<string>> newData)
    {
        _lock.EnterWriteLock();
        try
        {
            _locationToAdsMap.Clear();
            foreach (var item in newData)
            {
                _locationToAdsMap[item.Key] = item.Value;
            }
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public List<string> GetAdvertisingSpaces(string location)
    {
        _lock.EnterReadLock();
        try
        {
            var result = new List<string>();

            
            var currentLocation = location;
            while (!string.IsNullOrEmpty(currentLocation))
            {
                if (_locationToAdsMap.TryGetValue(currentLocation, out var ads))
                {
                    result.AddRange(ads);
                }

                
                var lastSlashIndex = currentLocation.LastIndexOf('/');
                currentLocation = lastSlashIndex >= 0
                    ? currentLocation.Substring(0, lastSlashIndex)
                    : null;
            }

            return result.Distinct().ToList();
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }
}