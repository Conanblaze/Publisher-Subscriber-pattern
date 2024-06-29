namespace Publisher_Subscriber_pattern.ImplementationWithEventAggregator
{
    public class ImplementationWithEventAggregator
    {
        public ImplementationWithEventAggregator()
        {
            EventAggregator eve = new EventAggregator();
            Publisher pub = new Publisher(eve);
            Subscriber sub = new Subscriber(eve);

            pub.PublishMessage();
        }
    }
}
