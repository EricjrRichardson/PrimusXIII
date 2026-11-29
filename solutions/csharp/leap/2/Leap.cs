public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        bool isLeapYear;
        if(year % 4 == 0 )
        {
            if(year % 100 == 0)
            {
                if(year % 400 == 0)
                {
                    return (isLeapYear = true);
                }
                
                return (isLeapYear = false);
            }

            return (isLeapYear = true);
        }

        return (isLeapYear = false);
    }

    // Console.WriteLine("Debug message");
}