namespace SOLID_Fundamentals
{
    public interface IWithdrawable
    {
        void Withdraw(decimal amount);
        bool IsWithdrawable(decimal amount);
    }

    public abstract class Account : IWithdrawable
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }
        public virtual bool IsWithdrawable(decimal amount) {
           return Balance >= amount;
        }

        public virtual void Withdraw(decimal amount)
        {
            if (IsWithdrawable(amount))
            {
                Balance -= amount;
            }
        
        }

        public virtual decimal CalculateInterest()
        {
            return Balance * 0.01m;
        }
    }

    public class SavingsAccount : Account
    {
        public decimal MinimumBalance { get; } = 100m;

        public override bool IsWithdrawable(decimal amount) { return Balance - amount < MinimumBalance; }
    }

    public class CheckingAccount : Account
    {
        public decimal OverdraftLimit { get; } = 500m;
        public override bool IsWithdrawable(decimal amount) { return Balance - amount < -OverdraftLimit; }

    }

    public class FixedDepositAccount : Account
    {
        public DateTime MaturityDate { get; }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }
        public override bool IsWithdrawable(decimal amount) { return (DateTime.Now < MaturityDate) && (amount > Balance); }
        public override decimal CalculateInterest()
        {
            return Balance * 0.05m;
        }
    }

    public class Bank
    {
        public void ProcessWithdrawal(IWithdrawable account, decimal amount)
        {
            account.Withdraw(amount);
            Console.WriteLine($"Successfully withdrew {amount}");
        }

        public void Transfer(IWithdrawable from, Account to, decimal amount)
        {
            from.Withdraw(amount);
            to.Deposit(amount);
        }
    }
}
