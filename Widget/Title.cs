namespace Widget
{
    public class Title
    {
        private static string GetTitlePadding(ref string title)
        {
            string output = "";

            for (int i = 0; i < title.Length; i++)
            {
                output += '-';
            }
            return output;
        }

        /// <summary>
        /// Print <paramref name="title"/> to Console with formatting.
        /// </summary>
        public static void Print(string title)
        {
            string padding = GetTitlePadding(ref title);

            Console.WriteLine($"----{padding}----");
            Console.WriteLine($"    {title}    ");
            Console.WriteLine($"----{padding}----\n");
        }
    }
}
