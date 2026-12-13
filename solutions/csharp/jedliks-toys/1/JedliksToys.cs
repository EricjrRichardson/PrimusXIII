class RemoteControlCar
{
    private int _distanceDriven = 0;
    private int _batteryLevel = 100;
    public static RemoteControlCar Buy()
    {
        RemoteControlCar car = new RemoteControlCar();
        return car;
    }

    public string DistanceDisplay()
    {
               
        return ($"Driven {_distanceDriven} meters");
    }

    public string BatteryDisplay()
    {
        if( _batteryLevel != 0)
        {
            return ($"Battery at {_batteryLevel}%");
        }

        else
        {
            return ("Battery empty");
        }
    }

    public void Drive()
    {
        if(_batteryLevel != 0)
        {
            _distanceDriven += 20;
            _batteryLevel -= 1;
        }

        return;
    }
}
