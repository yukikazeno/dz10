namespace EventLottery
{
    class Program
    {
        // 1. Загрузка и проверка списка студентов и групп
        static bool TryLoadGroups(
            FileStorage storage,
            LotteryService lottery,
            out Dictionary<string, List<Student>> groups)
        {
            groups = new Dictionary<string, List<Student>>();

            List<Student> allStudents = storage.LoadStudents();
            if (allStudents.Count == 0)
            {
                Console.WriteLine("Файл students.txt пуст или не найден.");
                return false;
            }

            groups = lottery.GroupStudentsByGroup(allStudents);
            if (groups.Count < 2)
            {
                Console.WriteLine("Ошибка: для проведения розыгрыша необходимо как минимум две группы.");
                return false;
            }

            return true;
        }

        // 2. Ввод и проверка данных о новом мероприятии
        static bool TryReadEventInfo(out string eventName, out string eventDate, out int perGroupCount)
        {
            eventName = string.Empty;
            eventDate = string.Empty;
            perGroupCount = 0;

            Console.Write("Введите название мероприятия: ");
            eventName = Console.ReadLine();

            Console.Write("Введите дату мероприятия (например, 30.11.2022): ");
            eventDate = Console.ReadLine();

            Console.Write("Сколько человек нужно от каждой группы? ");
            if (!int.TryParse(Console.ReadLine(), out perGroupCount) || perGroupCount <= 0)
            {
                Console.WriteLine("Некорректное количество участников.");
                return false;
            }

            return true;
        }

        // 3. Запрос списка добровольцев
        static List<string> ReadVolunteers(LotteryService lottery)
        {
            Console.WriteLine("Введите ФИО желающих участвовать самостоятельно через запятую (или нажмите Enter, чтобы пропустить):");
            string volunteersInput = Console.ReadLine();
            return lottery.ParseVolunteers(volunteersInput);
        }

        // 4. Проведение розыгрыша по всем группам
        static List<Student> RunLotteryForAllGroups(
            Dictionary<string, List<Student>> groups,
            int perGroupCount,
            List<string> volunteers,
            List<string> recentParticipants,
            LotteryService lottery)
        {
            List<Student> selectedStudents = new List<Student>();

            foreach (KeyValuePair<string, List<Student>> groupEntry in groups)
            {
                string groupName = groupEntry.Key;
                List<Student> groupMembers = groupEntry.Value;

                if (groupMembers.Count < perGroupCount)
                {
                    Console.WriteLine($"Внимание: в {groupName} всего {groupMembers.Count} чел., будут выбраны все.");
                }

                List<Student> chosenFromGroup = lottery.PickStudentsForGroup(
                    groupMembers,
                    perGroupCount,
                    volunteers,
                    recentParticipants
                );

                selectedStudents.AddRange(chosenFromGroup);
            }

            PrintResults(selectedStudents, volunteers, recentParticipants, lottery);

            return selectedStudents;
        }

        static void PrintResults(
            List<Student> selectedStudents,
            List<string> volunteers,
            List<string> recentParticipants,
            LotteryService lottery)
        {
            Console.WriteLine("\nРозыгрыш завершён! Выбранные участники:");
            foreach (Student st in selectedStudents)
            {
                string tag = "";
                if (lottery.ContainsIgnoreCase(volunteers, st.Name))
                {
                    tag = "по желанию";
                }
                else if (!lottery.ContainsIgnoreCase(recentParticipants, st.Name))
                {
                    tag = "по результату лотереи";
                }

                Console.WriteLine($"- {st} {tag}");
            }

            Console.WriteLine("\nДанные сохранены в файл events_history.txt.");
        }

        static void Main(string[] args)
        {
            FileStorage storage = new FileStorage("Resources/students.txt", "Resources/events_history.txt");
            LotteryService lottery = new LotteryService();

            if (!TryLoadGroups(storage, lottery, out Dictionary<string, List<Student>> groups))
                return;

            if (!TryReadEventInfo(out string eventName, out string eventDate, out int perGroupCount))
                return;

            List<string> volunteers = ReadVolunteers(lottery);
            List<string> recentParticipants = storage.GetRecentParticipants(3);

            List<Student> selectedStudents = RunLotteryForAllGroups(
                groups,
                perGroupCount,
                volunteers,
                recentParticipants,
                lottery
            );

            storage.SaveEventResult(eventDate, eventName, selectedStudents);
        }
    }
}
