using BuildLibrary;

namespace TumakovHomework11
{
    class Program
    {
        static void Main(string[] args)
        {
            Building build1 = Creator.CreateBuild(30, 9, 108, 3);
            Building build2 = Creator.CreateBuild(75, 25, 200, 2);
            Building build3 = Creator.CreateBuild(15, 5, 60, 4);

            Creator.GetAccountsInfo();

            uint numberToDelete = build2.BuildNum;

            Creator.RemoveBuild(numberToDelete);
            Console.WriteLine($"Здание No.{numberToDelete} удалено");

            Console.ReadKey();
        }
    }
}
