namespace Widget
{
    internal interface IDrawComponent
    {
        /// <summary>
        /// Draw component to Console.
        /// </summary>
        void Draw();
    }

    internal interface IInteractComponent
    {
        /// <summary>
        /// Handle key event.
        /// </summary>
        void HandleKey(ConsoleKeyInfo keyInfo);
    }
}
