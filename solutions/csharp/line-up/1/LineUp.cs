public static class LineUp
{
    public static string Format(string name, int number)
    {
        int lastDigit = number % 10;
        int lastTwoDigits = number % 100;
        string ordinalNumeral;
    
        if (lastDigit == 1 && lastTwoDigits != 11)
        {
            ordinalNumeral = "st";
        }

        else if (lastDigit == 2 && lastTwoDigits != 12)
        {
            ordinalNumeral = "nd";
        }

        else if (lastDigit == 3 && lastTwoDigits != 13)
        {
            ordinalNumeral = "rd";
        }

        else 
        {
            ordinalNumeral = "th";
        }       
        
        return ($"{name}, you are the {number}{ordinalNumeral} customer we serve today. Thank you!");
        
    }
}
