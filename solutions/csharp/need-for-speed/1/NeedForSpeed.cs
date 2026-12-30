public class RemoteControlCar
{
    private int speed;
    private int batteryDrained;
    private int distanceDriven = 0;
    private int batteryLevel = 100; 
   
    
    // TODO: define the constructor for the 'RemoteControlCar' class
    public RemoteControlCar(int speed, int batteryDrained)
    {      
        this.speed = speed; 
        this.batteryDrained = batteryDrained;  
        
    }
    

    public bool BatteryDrained()
    {
        if(batteryLevel == 0)
        {
            return true;
        }

        else if((batteryLevel - batteryDrained) < 0)
        {
            return true;
        }

        else 
        {
            return false;
        }
    }

    public int DistanceDriven()
    {
        
        return (this.distanceDriven);
    }

    public void Drive()
    {        
        
        if(batteryLevel - batteryDrained >= 0 )
        {
            this.distanceDriven += this.speed; 
            batteryLevel -= batteryDrained;
        }
        else
        {
             return;   
        }
    }

    public static RemoteControlCar Nitro()
    {
        var Car = new RemoteControlCar(50,4);       
        return Car;
    }
}

class RaceTrack
{
    private int distance;
    // TODO: define the constructor for the 'RaceTrack' class
    public RaceTrack(int distance)
    {
        this.distance = distance;
    }
    
    public bool TryFinishTrack(RemoteControlCar car)
    {
        
        
        while(car.DistanceDriven() < distance)
        {
            if(car.BatteryDrained() == false)
            {
                car.Drive(); 
                continue;
            }
            return false;
        }

        return true;
    }
}
