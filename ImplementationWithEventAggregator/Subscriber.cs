using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Publisher_Subscriber_pattern.ImplementationWithEventAggregator
{
    public class Subscriber
    {
        Subscription<MyMessage> myMessageToken;
        Subscription<int> intToken;
        EventAggregator eventAggregator;

        public Subscriber(EventAggregator eve)
        {
            eventAggregator = eve;
            eve.Subscribe<MyMessage>(this.Test);
            eve.Subscribe<int>(this.IntTest);
        }

        private void IntTest(int obj)
        {
            Console.WriteLine(obj);
        }

        private void Test(MyMessage test)
        {
            Console.WriteLine(test.ToString());
        }

        ~Subscriber()
        {
            eventAggregator.UnSbscribe(intToken);
            eventAggregator.UnSbscribe(myMessageToken);
        }
    }
}
