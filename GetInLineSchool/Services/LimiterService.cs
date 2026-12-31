using System.Collections.Concurrent;

namespace GetInLineSchool.Services
{
    public class LimiterService
    {
        private ConcurrentDictionary<string, ConcurrentQueue<DateTime>> Attempts { get; set; }
        public LimiterService(ConcurrentDictionary<string, ConcurrentQueue<DateTime>> attempts)
        {
            Attempts = attempts;
        }

        public bool IsBlocked(string key)//key - object that is being limited (email, username ...)
        {
            var times = Attempts.GetOrAdd(key, _ => new ConcurrentQueue<DateTime>());//gets the queue or creates new key-value pair

            lock (times)//lock the queue for this key to prevent race conditions
            {
                if (times.Count == 0)
                {
                    times.Enqueue(DateTime.UtcNow);//add new attempt
                    return false;
                }

                foreach (var time in times)//remove attempts older than 1 minute
                {
                    if (time.AddMinutes(1) < DateTime.UtcNow)
                    {
                        times.TryDequeue(out _);
                    }
                }

                times.Enqueue(DateTime.UtcNow);//add new attempt

                return times.Count > 3;//>3 returns true, otherwise false
            }
        }
    }
}