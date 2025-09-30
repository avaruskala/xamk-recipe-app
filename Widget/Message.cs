namespace Widget
{
    public class Message
    {
        /// <summary>
        /// Show message for user which is closed by key press.
        /// </summary>
        /// <param name="title">Title of message</param>
        /// <param name="body">Body of message</param>
        public static void Run(string title, string body)
        {
            Console.Clear();
            Title.Print(title);
            Console.WriteLine(body);
            Console.WriteLine("\nPaina mitä tahansa näppäintä jatkaaksesi...");
            Console.CursorVisible = false;
            _ = Console.ReadKey();
            Console.CursorVisible = true;
        }
    }
}
