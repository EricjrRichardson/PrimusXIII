static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        // double speedWork = speed;
        double successRate;
        
       if(speed == 0)
       {
           successRate = (0.0);
           return successRate;
       }
        else if(speed >= 1 && speed <=4 )
        {
            successRate = (100.0/100.0);
           return successRate;
        }

        else if(speed >= 5 && speed <=8 )
        {
            successRate = (90.0/100.0);
           return successRate;
        }

        else if(speed == 9)
       {
           successRate = (80.0/100.0);
           return successRate;
       }
        else if(speed == 10)
       {
           successRate = (77.0/100.0);
           return successRate;
       } 
        else
        {
            successRate = (0.0);
           return successRate;
        }

        
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        double SpeedWork = speed;
        double productionRatePerHour;
        double successRate = SuccessRate(speed);

        productionRatePerHour = (speed * 221.0 * successRate);
        return productionRatePerHour;
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        double productionRate = ProductionRatePerHour(speed);
        int ratePerMinute = ((int)productionRate/ 60);
        return ratePerMinute;
    }
}
