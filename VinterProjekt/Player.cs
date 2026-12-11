class Player
{
    string _userName;
    int _hp = 100;
    int _mp = 100;
    int maxHp = 100;
    int maxMp = 100;
    int defeatedEnemies;

    public int Hp //Edit hp value and make sure its not below 0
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
    public int Mp //Edit mp value and makes sure its not below 0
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
    public int getDefeatedEnemies() //Gives defeated enemy count
    {
        return defeatedEnemies;
    }
    public string UserName //Basic function to set username to desired name and check so name is not empty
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

    public void IncreaseDefeatedEnemies() //adds to killcount which effects stat scaling
    {
        defeatedEnemies++;
    }
    public void SetHpMax() //sets hp to max ammount
    {
        Mp = maxMp;
        Hp = maxHp;
    }
}