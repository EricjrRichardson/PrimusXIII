static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        
        if(balance < 0m)
        {
            return (3.213f);
        }
        else if (balance >= 0m && balance < 1000m)
        {
            return(0.5f); 
        }
        else if (balance >= 1000m && balance < 5000m)
        {
            return(1.621f);
        }
        else 
        {
            return(2.475f);
        }
        
    }

    public static decimal Interest(decimal balance)
    {
        decimal intrestRate = (decimal)InterestRate(balance);
        
        return (balance * (intrestRate/100));
    }

    public static decimal AnnualBalanceUpdate(decimal balance)
    {
        return (Interest(balance) + balance);
    }

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int desiredYears = 0;
        decimal balanceUpdated = balance;
        decimal annualBalance = AnnualBalanceUpdate(balanceUpdated);

        while(annualBalance < targetBalance)
        {
            annualBalance = AnnualBalanceUpdate(balanceUpdated);
            balanceUpdated = annualBalance;            
            desiredYears += 1;
        }
        
        

        return desiredYears;
    }
}
