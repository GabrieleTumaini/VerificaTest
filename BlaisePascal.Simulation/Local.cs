using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.Simulation
{
    public class Local
    {
        public string Name { get; set; }
        public List<LocalEvent> Events { get; set; }
        public Local(string name, List<LocalEvent> events)
        {
            Name = name;
            Events = events;
        }

        public void AddEvent(string name, DateOnly date, EventTag[] tags, int price)
        {
            LocalEvent events = new LocalEvent (name, date, tags, price);
            Events.Add(events);
        }

        public List<LocalEvent> MostExpensive()
        {
            List<LocalEvent> mostExpensive = new List<LocalEvent>();
            int maxPrice = 0;
            foreach (LocalEvent i in Events)
            {
                if (i.Price > maxPrice)
                {
                    maxPrice = i.Price;
                    mostExpensive.Clear();
                    mostExpensive.Add(i);
                }
                else if (i.Price == maxPrice)
                {
                    mostExpensive.Add(i);
                }
            }
            return mostExpensive;
        }

        public EventTag MostPopular() 
        {
            List<EventTag> mostPopular = new List<EventTag>();
            EventTag tag = 0;
            
        }
    }
}

