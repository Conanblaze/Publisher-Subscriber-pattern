namespace Publisher_Subscriber_pattern.ImplementationWithEvent
{
    public class Subscriber_T<T>
    {
        public IPublisher<T> Publisher { get; private set; }
        public Subscriber_T(IPublisher<T> publisher)
        {
            Publisher = publisher;
        }
    }
}
