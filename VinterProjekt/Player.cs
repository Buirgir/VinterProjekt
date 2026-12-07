class Player
{
    string _userName;
    int _hp = 100;
    int _mp = 100;
    int maxHp = 100;
    int maxMp = 100;
    int defeatedEnemies;

    public int Hp
    {
        get
        {
            return _hp;
        }
        set
        {
            _hp = Math.Clamp(value, 0, maxHp);
        }
    }
    public int Mp
    {
        get
        {
            return _mp;
        }
        set
        {
            _mp = Math.Clamp(value, 0, maxMp);
        }
    }
    public int getDefeatedEnemies()
    {
        return defeatedEnemies;
    }
    public string UserName
    {
        set
        {
            while(value == null || value == "")
            {
                Console.WriteLine("Invalid name, please choose another one");
                value = Console.ReadLine();
            }
            _userName = value;
        }
        get
        {
            return _userName;
        }
    }

    public void IncreaseDefeatedEnemies()
    {
        defeatedEnemies++;
    }
    public void SetHpMax()
    {
        Mp = maxMp;
        Hp = maxHp;
    }
}