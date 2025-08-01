namespace Task
{
    internal class Notification
    {
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public Notification(string message)
        {
            Message = message;
            Date = DateTime.Now;
        }
        public override string ToString()
        {
            return $"{Message} At {Date}";
        }
    }
}
