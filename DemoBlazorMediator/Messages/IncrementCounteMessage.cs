namespace DemoBlazorMediator.Messages
{
    public class IncrementCounteMessage
    {
        public IncrementCounteMessage(string text, int value)
        {
            Text = text;
            Value = value;
        }

        public string Text { get; }
        public int Value { get; }
    }
}
