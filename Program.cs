using Publisher_Subscriber_pattern;

internal class Program
{
    private static void Main(string[] args)
    {
        //Implementation with Event

        //Console.WriteLine("Hello, World!");
        //Client c = new Client();
        //Console.WriteLine();


        //Implementation with EventAggregator

        EventAggregator eve = new EventAggregator();
        Publisher pub = new Publisher(eve);
        Subscriber sub = new Subscriber(eve);

        pub.PublishMessage();

        Console.ReadLine();
    }
}