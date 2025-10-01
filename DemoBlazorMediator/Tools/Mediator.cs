namespace DemoBlazorMediator.Tools
{
    public class Mediator<TMessage>
    {
        public static Mediator<TMessage> Instance = new Mediator<TMessage>();

        private Mediator()
        {
        }

        private Action<TMessage>? _broadcast;

        public void Register(Action<TMessage> action)
        {
            _broadcast += action;
        }

        public void Unregister(Action<TMessage> action)
        {
            _broadcast -= action;
        }

        public void Send(TMessage message)
        {
            Console.WriteLine($"Nombre de méthodes : {_broadcast?.GetInvocationList().Length ?? 0}");
            _broadcast?.Invoke(message);
        }
    }
}
