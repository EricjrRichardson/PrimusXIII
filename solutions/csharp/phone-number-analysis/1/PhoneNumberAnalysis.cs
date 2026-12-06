public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        //Get first 3 numbers of the string and check if it is "212"
        string phoneNum = phoneNumber;
        string firstnumbers = phoneNum.Substring(0,3);
        bool isNewYork = (firstnumbers == "212");
        

        //Check the second triplet of numbers for "555"
        int secondTrips = (phoneNum.IndexOf("-") + 1);
        string secondNumbers = phoneNum.Substring(secondTrips,3);
        bool isFake = (secondNumbers == "555");

        //Send the Last 4 digits of the number 
        int lastFourDig = (phoneNum.IndexOf("-", secondTrips) + 1);
        string localNumber = phoneNum.Substring(lastFourDig,4);
        

        return (isNewYork, isFake, localNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {                
        return phoneNumberInfo.IsFake;
    }
}
