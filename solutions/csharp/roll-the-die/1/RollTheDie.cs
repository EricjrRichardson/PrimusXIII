public class Player
{
    public int RollDie()
    {
        Random rnd = new Random();
        int numberRoled = rnd.Next(1, 19);
        return numberRoled;
    }

    public double GenerateSpellStrength()
    {
        Random strength = new Random();
        double numberStrength = (strength.Next(0,100) + strength.NextDouble());
        return numberStrength;
    }
}
