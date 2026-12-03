namespace EventLottery
{
    public class FileStorage
    {
        private readonly string _studentsFile;
        private readonly string _eventsFile;

        public FileStorage(string studentsFile, string eventsFile)
        {
            _studentsFile = studentsFile;
            _eventsFile = eventsFile;
        }

        public List<Student> LoadStudents()
        {
            List<Student> list = new List<Student>();
            if (!File.Exists(_studentsFile))
            {
                return list;
            }

            string[] lines = File.ReadAllLines(_studentsFile);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length >= 2)
                {
                    Student st = new Student();
                    st.Name = parts[0].Trim();
                    st.Group = parts[1].Trim();
                    list.Add(st);
                }
            }

            return list;
        }

        public List<string> GetRecentParticipants(int lastEventsCount)
        {
            List<string> recent = new List<string>();
            if (!File.Exists(_eventsFile))
            {
                return recent;
            }

            string[] allLines = File.ReadAllLines(_eventsFile);
            List<string> nonEmptyLines = new List<string>();
            foreach (string line in allLines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    nonEmptyLines.Add(line);
                }
            }

            int startIndex = nonEmptyLines.Count - lastEventsCount;
            if (startIndex < 0)
            {
                startIndex = 0;
            }

            for (int i = startIndex; i < nonEmptyLines.Count; i++)
            {
                string[] parts = nonEmptyLines[i].Split(';');
                if (parts.Length < 3)
                {
                    continue;
                }

                string[] participants = parts[2].Split(',');
                foreach (string p in participants)
                {
                    int bracketIndex = p.IndexOf('(');
                    string name = bracketIndex > 0 ? p.Substring(0, bracketIndex).Trim() : p.Trim();
                    if (!string.IsNullOrEmpty(name))
                    {
                        recent.Add(name);
                    }
                }
            }

            return recent;
        }

        public void SaveEventResult(string date, string eventName, List<Student> participants)
        {
            List<string> formattedParticipants = new List<string>();
            foreach (Student p in participants)
            {
                formattedParticipants.Add($"{p.Name} ({p.Group})");
            }

            string participantsList = string.Join(", ", formattedParticipants);
            string record = $"{date}; {eventName}; {participantsList}\n";
            File.AppendAllText(_eventsFile, record);
        }
    }
}
