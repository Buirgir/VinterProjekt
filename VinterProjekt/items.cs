using System.Linq.Expressions;

class Item
{
    protected string _name = "Null";
    protected string _rarity = "Null";
    protected float _rarityMulti = 1;

    public string Name //Edits item name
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
    public string Rarity //Edits item rarity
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
    public float RarityMultiplier //Edits item multiplier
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
    public void RarityGen() //Generates a random rarity for a item and sets its ascosciated multiplier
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

    public int BaseDamage //Edits basedamage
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
    public string Element //Edits element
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

    public void generateWeapon() //Generates a weapon name, element and its ascosciated rarity and stats
    {
        //Chooses a name and element for the weapon, sets it and also gets a rarity and multi to make the final damage.
        string[] possibleNames = ["Axe", "Sword", "Greatsword", "Greataxe", "Gun", "Rifle"];
        string[] possibleElements = ["Electric", "Flaming", "Frozen", "Normal", "Earth"];
        _element = possibleElements[Random.Shared.Next(possibleElements.Length)];
        RarityGen();
        _name = $"{_rarity} {_element} {possibleNames[Random.Shared.Next(possibleNames.Length)]}";
        _baseDamage = Convert.ToInt32(Random.Shared.Next(5, 20) * _rarityMulti);
    }    
}

class Armour : Item
{
    int _defence;
    int _attackboost;
    int _manaBoost;

    public int Defence //Sets defence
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
    public int AttackBoost //Sets AttackBoost(Extra damage on top of default applying to weapon)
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
    public int ManaBoost //Sets mana boost(Extra mana which player can use on top of normal ammount)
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

    public void generateArmour() //Function which generates armour name, rarity and its various stats
    {
        string[] possibleNames = ["Warrior's chestplate", "Iron chestplate", "Mage's robe"];
        RarityGen();

        _name = _rarity + possibleNames[Random.Shared.Next(possibleNames.Length)];
        _defence = Convert.ToInt32(Random.Shared.Next(7) * _rarityMulti);
        _attackboost = Convert.ToInt32(Random.Shared.Next(5) * _rarityMulti);
        _manaBoost = Convert.ToInt32(Random.Shared.Next(80) * _rarityMulti);

    }    
}
