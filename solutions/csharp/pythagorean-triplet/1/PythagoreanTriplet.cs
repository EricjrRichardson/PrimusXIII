public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        int sumThirds = sum;

        List <(int a, int b, int c)> pythagoreanList = new();

        
        
        for (var a = 1; a < sumThirds; a++)
        {
            for (var b = a + 1; b < sumThirds; b++)
            {
                int c = sumThirds - a - b;
                
                if(c > b)
                {
                    if (a * a + b * b == c*c )
                    {
                        
                        pythagoreanList.Add((a, b, c));
                        
                    }
                    
                }
                
            }
        }

        return pythagoreanList;
    }
}


/// the number needs to divided into 3 seperate numbers