using Publisher_Subscriber_pattern.ImplementationWithEvent;
using Publisher_Subscriber_pattern.ImplementationWithEventAggregator;

internal class Program
{
    private static void Main(string[] args)
    {
        //Implementation with Event
        Console.WriteLine("ImplementationWithEvent");
        ImplementationWithEvent implementationWithEvent = new ImplementationWithEvent();


        //Implementation with EventAggregator
        Console.WriteLine("\nImplementationWithEventAggregator");
        ImplementationWithEventAggregator implementationWithEventAggregator = new ImplementationWithEventAggregator();

        Console.ReadLine();
    }
}