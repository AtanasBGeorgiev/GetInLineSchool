using System.Collections.Concurrent;

namespace GetInLineSchool.Services
{
    public class LimiterService
    {
        private readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _attempts;
        private int _maxAttempts { get; set; }
        private int _periodInMinutes { get; set; }
        public LimiterService(ConcurrentDictionary<string, ConcurrentQueue<DateTime>> attempts, int maxAttempts = 3, int periodInMinutes = 1)
        {
            _attempts = attempts;
            _maxAttempts = maxAttempts;
            _periodInMinutes = periodInMinutes;
        }

        public bool IsBlocked(string key)//key - object that is being limited (email, username ...)
        {
            var times = _attempts.GetOrAdd(key, _ => new ConcurrentQueue<DateTime>());//gets the queue or creates new key-value pair

            lock (times)//lock the queue for this key to prevent race conditions
            {
                if (times.Count == 0)
                {
                    times.Enqueue(DateTime.UtcNow);//add new attempt
                    return false;
                }

                foreach (var time in times)//remove attempts older than 1 minute
                {
                    if (time.AddMinutes(_periodInMinutes) < DateTime.UtcNow)
                    {
                        times.TryDequeue(out _);
                    }
                }

                times.Enqueue(DateTime.UtcNow);//add new attempt

                return times.Count > _maxAttempts;//>3 returns true, otherwise false
            }
        }
    }
}