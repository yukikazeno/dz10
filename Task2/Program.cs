namespace HobbyTracker
{
    class Program
    {
        static List<Person> CreatePeople()
        {
            List<Person> people = new List<Person> {};
            byte createRunning = 1;
            while (createRunning == 1)
            {
                Console.Write("Введите имя человека: ");
                string name = Console.ReadLine();
                Person person = new Person(name);
                byte hobbyRunning = 1;
                while (hobbyRunning == 1)
                {
                    Console.Write($"Введите увлечение для {name}: ");
                    string hobby = Console.ReadLine();
                    Console.Write($"Введите реакцию на событие «{hobby}»: ");
                    string reaction = Console.ReadLine();
                    person.AddHobby(hobby, reaction);
                    Console.Clear();
                    Console.Write("Добавить еще одно увлечение для этого человека? (1 - да, 0 - нет): ");
                    hobbyRunning = byte.TryParse(Console.ReadLine(), out byte tempHobbyRunning) ? tempHobbyRunning : (byte)0;
                }
                people.Add(person);
                Console.Write("Добавить еще одного человека? (1 - да, 0 - нет): ");
                Console.Clear();
                createRunning = byte.TryParse(Console.ReadLine(), out byte tempCreateRunning) ? tempCreateRunning : (byte)0;
            }
            return people;
        }

        static void SubscribePeople(EventPublisher publisher, List<Person> people)
        {
            foreach (Person person in people)
            {
                publisher.OnEventOccurred += person.CheckEvent;
            }
        }

        static List<string> GetUniqueHobbies(List<Person> people)
        {
            List<string> uniqueHobbies = new List<string>();

            foreach (Person person in people)
            {
                foreach (string hobby in person.HobbiesWithReactions.Keys)
                {
                    bool exists = false;
                    string lowerHobby = hobby.Trim().ToLower();

                    foreach (string existing in uniqueHobbies)
                    {
                        if (existing.Trim().ToLower() == lowerHobby)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        uniqueHobbies.Add(hobby);
                    }
                }
            }

            return uniqueHobbies;
        }

        static string ReadUserEvent(List<string> availableHobbies)
        {
            Console.WriteLine("Список отслеживаемых событий:");
            for (int i = 0; i < availableHobbies.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableHobbies[i]}");
            }

            Console.Write("\nВведите название события (или его номер из списка): ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            if (int.TryParse(input.Trim(), out int choice) && choice >= 1 && choice <= availableHobbies.Count)
            {
                return availableHobbies[choice - 1];
            }

            return input.Trim();
        }

        static void Main(string[] args)
        {
            EventPublisher publisher = new EventPublisher();
            List<Person> people = CreatePeople();

            SubscribePeople(publisher, people);

            List<string> availableHobbies = GetUniqueHobbies(people);
            string selectedEvent = ReadUserEvent(availableHobbies);

            if (string.IsNullOrEmpty(selectedEvent))
            {
                Console.WriteLine("Событие не введено.");
                return;
            }

            Console.WriteLine($"\nПроизошло событие: «{selectedEvent}»");
            publisher.TriggerEvent(selectedEvent);
        }
    }
}
