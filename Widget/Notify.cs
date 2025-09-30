namespace Widget
{
    public class Notify
    {
        /// <summary>
        /// Show message for user for <paramref name="secondsTime"/> specified amount of time.
        /// </summary>
        /// <param name="title">Title of message</param>
        /// <param name="body">Body of message</param>
        /// <param name="secondsTime">Seconds of which to show the message</param>
        public static void Run(string title, string body, int secondsTime)
        {
            Title.Print(title);
            Console.WriteLine(body);
            Thread.Sleep(secondsTime * 1000);
        }
    }
}
