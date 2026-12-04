using BankLibrary;
namespace Tumakov
{
    class Program
    {
        static void Main(string[] args)
        {
            AccountFabric accountFabric = new AccountFabric();
            ulong accNum1 = accountFabric.CreateBankAccount(AccountType.Текущий, 1000m);
            ulong accNum2 = accountFabric.CreateBankAccount(AccountType.Сберегательный);
            ulong accNum3 = accountFabric.CreateBankAccount(5000m);

            Console.WriteLine("Созданные счета");
            accountFabric.GetAccountsInfo();

            BankAccount account1 = accountFabric.GetBankAccount(accNum1);
            if (account1 != null)
            {
                account1.PutMoney(500m);
                account1.TakeMoney(200m);
                Console.WriteLine("Информация по первому счёту после операций");
                account1.DisplayInfo();
            }


            Console.WriteLine("\nОставшиеся счета в фабрике");
            accountFabric.GetAccountsInfo();

            BankAccount acc1 = accountFabric.GetBankAccount(accNum1);
            BankAccount acc1Copy = accountFabric.GetBankAccount(accNum1); 
            BankAccount acc2 = accountFabric.GetBankAccount(accNum2);

            Console.WriteLine("Информация о счетах:");
            Console.WriteLine(acc1);
            Console.WriteLine(acc2);

            Console.WriteLine($"\nacc1 == acc1Copy: {acc1 == acc1Copy}");
            Console.WriteLine($"acc1 == acc2: {acc1 == acc2}");
            Console.WriteLine($"acc1 != acc2: {acc1 != acc2}");

            Console.WriteLine($"\nacc1.Equals(acc1Copy): {acc1.Equals(acc1Copy)}");
            Console.WriteLine($"acc1.Equals(acc2): {acc1.Equals(acc2)}");
            Console.WriteLine($"Хеш-код acc1: {acc1.GetHashCode()}");
            Console.WriteLine($"Хеш-код acc2: {acc2.GetHashCode()}");

            accountFabric.DeleteBankAccount(accNum2);
            accountFabric.GetAccountsInfo();

            Console.ReadKey();
        }
    }
}