namespace Widget
{
    interface IDrawComponent
    {
        void Draw();
    }

    interface IInteractComponent
    {
        void HandleKey(ConsoleKeyInfo keyInfo);
    }
}
