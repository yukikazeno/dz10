namespace BankLibrary
{
    public class AccountFabric
    {
        private readonly Dictionary<ulong, BankAccount> _accounts = new Dictionary<ulong, BankAccount>();

        public ulong CreateBankAccount(AccountType accType, decimal balance)
        {
            BankAccount account = new BankAccount(accType, balance);
            _accounts.Add(account.AccNumber, account);
            return account.AccNumber;
        }
        public ulong CreateBankAccount(AccountType accType)
        {
            BankAccount account = new BankAccount(accType);
            _accounts.Add(account.AccNumber, account);
            return account.AccNumber;
        }
        
        public ulong CreateBankAccount(decimal balance)
        {
            BankAccount account = new BankAccount(balance);
            _accounts.Add(account.AccNumber, account);
            return account.AccNumber;
        }

        public void DeleteBankAccount(ulong accNumber)
        {
            if (_accounts.ContainsKey(accNumber))
            {
                _accounts.Remove(accNumber);
            }
            else
            {
                throw new ArgumentException($"Такого аккаунта не существует.");
            }
        }

        public void GetAccountsInfo()
        {
            foreach(var account in _accounts)
            {
                _accounts[account.Key].DisplayInfo();
                Console.WriteLine();
            }
        }

        public BankAccount GetBankAccount(ulong accNumber)
        {
            if (_accounts.ContainsKey(accNumber))
            {
                return _accounts[accNumber];
            }
            else
            {
                throw new ArgumentException($"Такого аккаунта не существует.");
            }
        }
    }
}
