using System.Linq.Expressions;

class Item
{
    protected string _name = "Null";
    protected string _rarity = "Null";
    protected float _rarityMulti = 1;

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }
    public string Rarity
    {
        get
        {
            return _rarity;
        }
        set
        {
            _rarity = value;
        }
    }
    public float RarityMultiplier
    {
        get
        {
            return _rarityMulti;
        }
        set
        {
            _rarityMulti = value;
        }
    }
    public void RarityGen()
    {
        int rarityInt = Random.Shared.Next(1, 100);
        if(rarityInt <= 60)
        {
            _rarity = "Common";
            _rarityMulti = 1;
        }
        else if(rarityInt >60 && rarityInt <= 80)
        {
            _rarity = "Rare";
            _rarityMulti = 1.2f;
        }
        else if(rarityInt > 80 && rarityInt <= 95)
        {
            _rarity = "Epic";
            _rarityMulti = 1.5f;
        }
        else if(rarityInt > 95)
        {
            _rarity = "Epic";
            _rarityMulti = 3;
        }
        else
        {
            _rarity = "Common";
            _rarityMulti = 1;
        }
    }
}

class Weapon : Item
{
    int _baseDamage;
    string _element;

    public int BaseDamage
    {
        get
        {
            return _baseDamage;
        }
        set
        {
            _baseDamage = value;
        }
    }
    public string Element
    {
        get
        {
            return _element;
        }
        set
        {
            _element = value;
        }
    }

    public void generateWeapon()
    {
        //Chooses a name and element for the weapon, sets it and also gets a rarity and multi to make the final damage.
        string[] possibleNames = ["Axe", "Sword", "Greatsword", "Greataxe", "Gun", "Rifle"];
        string[] possibleElements = ["Electric", "Flaming", "Frozen", "Normal", "Earth"];
        _element = possibleElements[Random.Shared.Next(possibleElements.Length)];
        RarityGen();
        _name = _rarity + _element + possibleNames[Random.Shared.Next(possibleNames.Length)];
        _baseDamage = Convert.ToInt32(Random.Shared.Next(5, 20) * _rarityMulti);
    }    
}

class Armour : Item
{
    int _defence;
    int _attackboost;
    int _manaBoost;

    public int Defence
    {
        get
        {
            return _defence;
        }
        set
        {
            _defence = value;
        }
    }
    public int AttackBoost
    {
        get
        {
            return _attackboost;
        }
        set
        {
            _attackboost = value;
        }
    }
    public int ManaBoost
    {
        get
        {
            return _manaBoost;
        }
        set
        {
            _manaBoost = value;
        }
    }

    public void generateArmour()
    {
        string[] possibleNames = ["Warrior's chestplate", "Iron chestplate", "Mage's robe"];
        string[] possibleElements = ["Electric", "Flaming", "Frozen", "Normal", "Earth"];
        RarityGen();

        _name = _rarity + possibleNames[Random.Shared.Next(possibleNames.Length)];
        _defence = Convert.ToInt32(Random.Shared.Next(7) * _rarityMulti);
        _attackboost = Convert.ToInt32(Random.Shared.Next(5) * _rarityMulti);
        _manaBoost = Convert.ToInt32(Random.Shared.Next(80) * _rarityMulti);

    }    
}
