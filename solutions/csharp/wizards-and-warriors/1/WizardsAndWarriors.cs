abstract class Character
{
    private string characterStore;   
        
    protected Character(string characterType)
    {
        characterStore = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        return false;
    }

    public override string ToString()
    {
        return ($"Character is a {characterStore}");
    }
}

class Warrior : Character
{
    public Warrior() : base("Warrior")
    {
    }

    public override int DamagePoints(Character target)
    {
         
        if(target.Vulnerable() == true )
        {
            return 10;
        }
        else
        {
            return 6;
        }
    }
}

class Wizard : Character
{
    private bool spellPrepared;
    public Wizard() : base("Wizard")
    {
        
    }

    public override bool Vulnerable()
    {
        if(spellPrepared == true)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public override int DamagePoints(Character target)
    {
        if(spellPrepared == true)
        {
            return 12;
        }
        else
        {
            return 3;
        }
    }

    public void PrepareSpell()
    {
        spellPrepared = true;
    }
}
