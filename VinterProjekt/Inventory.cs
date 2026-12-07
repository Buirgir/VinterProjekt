using System.ComponentModel;

class Inventory
{
    List<Item> items = [];
    List<Item> equippedItems = [];

    public void PrintItems()
    {
        //prints all items inside inventory
        Console.WriteLine("Inventory:");
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i}.{items[i].Name}");
        }
    }
    public void PrintEquippedItems()
    {
        //prints all equipped items
        Console.WriteLine("Equipped items:");
        for (int i = 0; i < equippedItems.Count; i++)
        {
            Console.WriteLine($"{i}.{equippedItems[i].Name}");
        }
    }

    public void equipItem(int slotNumber)
    {
        //Translates inventory slot to item and runs through other equip function
        Item chosenItem = items[slotNumber];
        equipItem(chosenItem);
    }

    public void equipItem(Item chosenItem)
    {
        //Checks if a weapon is equipped and removes it if it is before replacing it with the new one
        if(chosenItem is Weapon)
        {
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(equippedItems[i] is Weapon)
                {
                    items.Add(equippedItems[i]);
                    equippedItems.RemoveAt(i);
                    Console.WriteLine($"You unequipped {equippedItems[i].Name} and equipped {chosenItem.Name}");
                }
            }
        }
        //Checks if armour is equipped and removes it if it is before replacing it with the new one
        else if(chosenItem is Armour)
        {
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(equippedItems[i] is Armour)
                {
                    items.Add(equippedItems[i]);
                    equippedItems.RemoveAt(i);
                    Console.WriteLine($"You unequipped {equippedItems[i].Name} and equipped {chosenItem.Name}");
                }
            }
        }
        //Equips the new item (chosenitem)
        equippedItems.Add(chosenItem);
    }
    //Function to tell player what stats a weapon has
    public void PrintItemStats(int slot)
    {
        if(items[slot] is Weapon w)
        {
            Console.WriteLine($"Inspected weapon name is {w.Name}");
            Console.WriteLine($"Inspected weapon damage is {w.BaseDamage}");
            Console.WriteLine($"Inspected weapon element is {w.Element}");
            Console.WriteLine("--------------------------------------");
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(equippedItems[i] is Weapon ww)
                {
                    Console.WriteLine($"Equipped weapon name is {ww.Name}");
                    Console.WriteLine($"Equipped weapon damage is {ww.BaseDamage}");
                    Console.WriteLine($"Equipped weapon element is {ww.Element}");
                }
            }
        }
        if(items[slot] is Armour a)
        {
            Console.WriteLine($"Inspected Armour name is {a.Name}");
            Console.WriteLine($"Inspected Armour defence is {a.Defence}");
            Console.WriteLine($"Inspected Armour attack boost is {a.AttackBoost}");
            Console.WriteLine($"Inspected Armour mana boost is {a.ManaBoost}");
            Console.WriteLine("--------------------------------------");
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(equippedItems[i] is Armour aa)
                {
                    Console.WriteLine($"Equipped Armour name is {aa.Name}");
                    Console.WriteLine($"Equipped Armour Defence is {aa.Defence}");
                    Console.WriteLine($"Equipped Armour attack boost is {aa.AttackBoost}");
                    Console.WriteLine($"Equipped Armour mana boost is {aa.ManaBoost}");
                }
            }
        }
    }
    public void starterInventory()
    {
        Weapon starterWeapon = new();
        starterWeapon.BaseDamage = 3;
        starterWeapon.RarityMultiplier = 1;
        starterWeapon.Element = "Normal";
        starterWeapon.Name = "Broken Sword";

        Armour starterArmour = new();
        starterArmour.Name = "Broken Armour";
        starterArmour.Defence = 1;
        starterArmour.ManaBoost = 0;
        starterArmour.AttackBoost = 0;

        equipItem(starterWeapon);
        equipItem(starterArmour);
    }
}