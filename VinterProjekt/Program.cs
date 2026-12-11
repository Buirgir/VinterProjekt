using System.Resources;

Console.WriteLine("Welcome to WINTER ADVENTURE");
//Creates chracter and starter inventory
Player mainCharacter = new();
Inventory playerInventory = new();
playerInventory.starterInventory();
Weapon w = new();
w.generateWeapon();
playerInventory.PrintItemStats(w, false);
Console.ReadLine();

Console.WriteLine("What do you wish to name your character");
mainCharacter.UserName = Console.ReadLine();

while(mainCharacter.Hp >= 1)
{
    mainCharacter.SetHpMax();
    Enemy currentEnemy = new();
    currentEnemy.generateEnemy(mainCharacter);
    Console.WriteLine($"You are fighting {currentEnemy.Name}");
    startRound(currentEnemy);
    Console.ReadLine();
}



Console.ReadLine();




void startRound(Enemy currentEnemy)
{
    
}
