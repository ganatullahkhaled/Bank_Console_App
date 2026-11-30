namespace Bank_Console_App.Models
{
    public class Bank
    {
        private const int Capacity = 10;
        private readonly Account?[] accounts = new Account?[Capacity];
        private int count;

        public bool AddAccount(Account account)
        {
            if (count >= Capacity)
                return false;

            accounts[count] = account;
            count++;
            return true;
        }

        public Account? FindAccount(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (accounts[i]!.Id == id)
                    return accounts[i];
            }
            return null;
        }

        public Account? this[int id]
        {
            get { return FindAccount(id); }
        }
    }
}