internal class Program
{
    private static void Main(string[] args)
    {
        // Användning
        IMessage msg = new SimpleMessage();
        msg = new ExcitedMessage(msg);
        msg = new FancyMessage(msg);
        Console.WriteLine(msg.GetContent());
    }
    // Component
    interface IMessage
    {
        string GetContent();
    }
    // Concrete Component
    class SimpleMessage : IMessage
    {
        public string GetContent() => "Hej";
    }
    // Base Decorator
    abstract class MessageDecorator : IMessage
    {
        protected IMessage _message;
        public MessageDecorator(IMessage message) => _message = message;
        public abstract string GetContent();
    }
    // Concrete Decorators
    class ExcitedMessage : MessageDecorator
    {
        public ExcitedMessage(IMessage message) : base(message) { }
        public override string GetContent() => _message.GetContent() + "!!!";
    }
    class FancyMessage : MessageDecorator
    {
        public FancyMessage(IMessage message) : base(message) { }
        public override string GetContent() => "***" + _message.GetContent() + "***";
    }
}