public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max)
    {
        
        int Max = max + 1;        
        int sum = 0;
        

        for (var i = 1; i < Max ; i++)
        {            
            sum = sum += i;
        }

        return sum * sum;
    
        
        
    }

    public static int CalculateSumOfSquares(int max)
    {
        int Max = max + 1;        
        int sum = 0;
        

        for (var i = 1; i < Max ; i++)
        {    
            sum += (i * i);
        }

        return sum;
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        int SumOfSuare = CalculateSumOfSquares(max);
        int SquareOfSum = CalculateSquareOfSum(max);

        return SquareOfSum - SumOfSuare;
    }
}