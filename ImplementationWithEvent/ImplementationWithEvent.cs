namespace Publisher_Subscriber_pattern.ImplementationWithEvent
{
    public class ImplementationWithEvent
    {
        private readonly IPublisher<int> IntPublisher;
        private readonly Subscriber_T<int> IntSublisher1;
        private readonly Subscriber_T<int> IntSublisher2;

        public ImplementationWithEvent()
        {
            IntPublisher = new Publisher_T<int>();//create publisher of type integer  

            IntSublisher1 = new Subscriber_T<int>(IntPublisher);//subscriber 1 subscribe to integer publisher  
            IntSublisher1.Publisher.DataPublisher += publisher_DataPublisher1;//event method to listen publish data  

            IntSublisher2 = new Subscriber_T<int>(IntPublisher);//subscriber 2 subscribe to interger publisher  
            IntSublisher2.Publisher.DataPublisher += publisher_DataPublisher2;//event method to listen publish data  

            IntPublisher.PublishData(10); // publisher publish message  
        }

        void publisher_DataPublisher1(object sender, MessageArgument<int> e)
        {
            Console.WriteLine("Subscriber 1 : " + e.Message);
        }

        void publisher_DataPublisher2(object sender, MessageArgument<int> e)
        {
            Console.WriteLine("Subscriber 2 : " + e.Message);
        }
    }
}
