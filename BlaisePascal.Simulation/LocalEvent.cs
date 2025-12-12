namespace BlaisePascal.Simulation
{
    public class LocalEvent
    {
        public string Name { get; set; }
        public DateOnly Date { get; set; }
        public EventTag[] Tag { get; set; }
        public int Price { get; set; }

        public LocalEvent(string name, DateOnly date, EventTag[] tag, int price)
        {
            Name = name;
            Date = date;
            Tag = tag;
            Price = price;
        }

        public bool ContainsTag(EventTag tag)
        {
            foreach (EventTag i in Tag)
            {
                if (i == tag)
                {
                    return true;
                }
            }
            return false;
        }

        public bool ContainsTags(EventTag[] tag)
        {
            foreach (EventTag j in tag)
            {
                if (!ContainsTag(j))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
