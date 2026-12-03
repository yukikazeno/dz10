namespace EventLottery
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Group})";
        }
    }
}