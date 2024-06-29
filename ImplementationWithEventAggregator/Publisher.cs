namespace Publisher_Subscriber_pattern.ImplementationWithEventAggregator
{
    public class Publisher
    {
        EventAggregator EventAggregator;
        public Publisher(EventAggregator eventAggregator)
        {
            EventAggregator = eventAggregator;
        }

        public void PublishMessage()
        {
            EventAggregator.Publish(new MyMessage());
            EventAggregator.Publish(10);
            EventAggregator.Publish(11);
        }
    }
}
