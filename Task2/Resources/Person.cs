namespace HobbyTracker
{
    public class Person
    {
        public string Name { get; set; }
        public Dictionary<string, string> HobbiesWithReactions { get; set; }

        public Person(string name)
        {
            Name = name;
            HobbiesWithReactions = new Dictionary<string, string>();
        }

        public void AddHobby(string hobby, string reaction)
        {
            HobbiesWithReactions[hobby] = reaction;
        }

        public void CheckEvent(string eventName)
        {
            string lowerEvent = eventName.Trim().ToLower();

            foreach (KeyValuePair<string, string> pair in HobbiesWithReactions)
            {
                if (pair.Key.Trim().ToLower() == lowerEvent)
                {
                    Console.WriteLine($"{Name} (хобби: {pair.Key}) реагирует: «{pair.Value}»");
                }
            }
        }
    }
}
