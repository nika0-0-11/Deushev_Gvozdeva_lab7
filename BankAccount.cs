class BankAccount
{
    public string accountNumber;
    private decimal balance;

    public BankAccount(string accountNumber, decimal balance)
    {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            this.balance += amount;
            Console.WriteLine($"Счет пополнен на {amount} \n");
        }
        else
        {
            Console.WriteLine("Сумма пополнения должна быть положительной \n");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            Console.WriteLine("Сумма снятия должна быть положительной \n");
            return;
        }
        else if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Со счета снято {amount}  руб \n");
        }
        else
        {
            Console.WriteLine("Недостаточно средтсв на счете \n");
        }
    }

    public void PrintBalance()
    {
        Console.WriteLine($"Текущий баланс: {balance} \n");
    }

}