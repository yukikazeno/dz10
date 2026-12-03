namespace EventLottery
{
    public class LotteryService
    {
        private readonly Random _rng = new Random();

        public bool ContainsIgnoreCase(List<string> list, string targetName)
        {
            string lowerTarget = targetName.ToLower();

            foreach (string item in list)
            {
                if (item.ToLower() == lowerTarget)
                {
                    return true;
                }
            }

            return false;
        }

        public Dictionary<string, List<Student>> GroupStudentsByGroup(List<Student> students)
        {
            Dictionary<string, List<Student>> groups = new Dictionary<string, List<Student>>();

            foreach (Student st in students)
            {
                if (!groups.ContainsKey(st.Group))
                {
                    groups[st.Group] = new List<Student>();
                }
                groups[st.Group].Add(st);
            }

            return groups;
        }

        public List<string> ParseVolunteers(string input)
        {
            List<string> volunteers = new List<string>();
            if (string.IsNullOrWhiteSpace(input))
            {
                return volunteers;
            }

            string[] names = input.Split(',');
            foreach (string rawName in names)
            {
                string trimmed = rawName.Trim();
                if (!string.IsNullOrEmpty(trimmed) && !ContainsIgnoreCase(volunteers, trimmed))
                {
                    volunteers.Add(trimmed);
                }
            }

            return volunteers;
        }

        public List<Student> PickStudentsForGroup(
            List<Student> members,
            int neededCount,
            List<string> volunteers,
            List<string> recentParticipants)
        {
            List<Student> chosen = new List<Student>();
            List<Student> remaining = new List<Student>(members);

            for (int i = remaining.Count - 1; i >= 0 && chosen.Count < neededCount; i--)
            {
                if (ContainsIgnoreCase(volunteers, remaining[i].Name))
                {
                    chosen.Add(remaining[i]);
                    remaining.RemoveAt(i);
                }
            }

            while (chosen.Count < neededCount && remaining.Count > 0)
            {
                int totalWeight = 0;
                foreach (Student st in remaining)
                {
                    totalWeight += ContainsIgnoreCase(recentParticipants, st.Name) ? 1 : 4;
                }

                int roll = _rng.Next(0, totalWeight);
                int cumulative = 0;

                for (int i = 0; i < remaining.Count; i++)
                {
                    int weight = ContainsIgnoreCase(recentParticipants, remaining[i].Name) ? 1 : 4;
                    cumulative += weight;

                    if (roll < cumulative)
                    {
                        chosen.Add(remaining[i]);
                        remaining.RemoveAt(i);
                        break;
                    }
                }
            }
            return chosen;
        }
    }
}
