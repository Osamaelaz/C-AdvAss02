namespace Task
{
    internal class System
    {
        public List<Notification> history = new List<Notification>();
        public LinkedList<Notification> livefeed = new LinkedList<Notification>();

        public void AddNotification(string message)
        {
            Notification n = new Notification(message);
            history.Add(n);
            livefeed.AddFirst(n);
        }
        public void RemoveOldestLive()
        {
            if (livefeed.Count > 0) livefeed.RemoveLast();
            else Console.WriteLine("livefeed is empty");
        }
        public void DisplayHistory(int count)
        {
            Console.WriteLine("\n------------ History --------------\n");
            foreach (var item in history.Take(count))
            {
                Console.WriteLine(item);
            }
        }
        public void DisplayLiveFeed(int count)
        {
            Console.WriteLine("\n------------ LiveFeed --------------\n");
            foreach (var item in livefeed.Take(count))
            {
                Console.WriteLine(item);
            }
        }

    }
}
