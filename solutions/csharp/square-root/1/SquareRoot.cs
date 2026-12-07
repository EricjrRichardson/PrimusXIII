public static class SquareRoot
{
    public static int Root(int number)
    {
        int num = number;
        int squaredRoot = 0;

        for ( int i = 0; i <= num; i++)
        {
            if ((i * i) == num)
            {
                squaredRoot = i;
                break;                
            }
            
        }

        return squaredRoot;
    }
}
