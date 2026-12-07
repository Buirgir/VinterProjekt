class Enemy
{
    string enemyName;
    int _hp;
    int maxHp = 100;
    string[] possibleNames = ["Gorlock", "Orc lord", "Zombie", "Dwarf", "Baby Dragon", "Snow Giant"];
    public void generateEnemy(Player Player)
    {
        int nameInt = Random.Shared.Next(possibleNames.Length);
        enemyName = possibleNames[nameInt];
        float floatMaxHp = maxHp * Math.Max((Player.getDefeatedEnemies() * 0.3f), 1);
        maxHp = Convert.ToInt32(floatMaxHp);

    }

    public int Hp
    {
        get
        {
            return _hp;
        }
        set
        {
            _hp = Math.Max(value, 0);
            if(_hp > maxHp) _hp = maxHp;
        }
    }
    public string Name
    {
        get
        {
            return enemyName;
        }
    }
    public void ResetStats()
    {
        _hp = maxHp;

    }
}