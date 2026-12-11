using System.ComponentModel;

class Inventory
{
    List<Item> items = [];
    List<Item> equippedItems = [];

    public void PrintItems() //Prints all items contained inside inventory
    {
        //prints all items inside inventory
        Console.WriteLine("Inventory:");
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i}.{items[i].Name}");
        }
    }
    public void PrintEquippedItems() //Prints all items which are currently equipped
    {
        //prints all equipped items
        Console.WriteLine("Equipped items:");
        for (int i = 0; i < equippedItems.Count; i++)
        {
            Console.WriteLine($"{i}.{equippedItems[i].Name}");
        }
    }

    public void equipItem(int slotNumber) //Funtion to equip item which takes a slot number and runs it through main function after
    {
        //Translates inventory slot to item and runs through other equip function
        Item chosenItem = items[slotNumber];
        equipItem(chosenItem);
        items.RemoveAt(slotNumber);
    }

    public void equipItem(Item chosenItem) //Equips item and makes sure no other item is in the same slot
    {
        //Checks if a weapon is equipped and removes it if it is before replacing it with the new one
        if(chosenItem is Weapon)
        {
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(equippedItems[i] is Weapon)
                {
                    //Removes the item equipped in same slot and moves it to inventory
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
                    //Removes the item equipped in same slot and moves it to inventory
                    items.Add(equippedItems[i]);
                    equippedItems.RemoveAt(i);
                    Console.WriteLine($"You unequipped {equippedItems[i].Name} and equipped {chosenItem.Name}");
                }
            }
        }
        //Equips the new item (chosenitem)
        equippedItems.Add(chosenItem);
    }
    
    public void PrintItemStatsFromInventory(int slot) //Gets item from inventory and runs it through main PrintItemStats function
    {
        string c = PrintItemStats(items[slot], false);
        if(c == "1")
        {
            items.RemoveAt(slot);
        }
    }
    public void PrintItemStatsFromEquippedItems(int slot) //Gets item from equipped items and runs it through main PrintItemStats function
    {
        PrintItemStats(equippedItems[slot], true);
    }
    public string PrintItemStats(Item inspectedItem, bool leaveThisFalse) //Writes stats of item which player chooses to inspect and compares it to the currently equipped one, 
    {
        if(inspectedItem is Weapon w)
        {
            Console.WriteLine($"Inspected weapon name is {w.Name}");
            Console.WriteLine($"Inspected weapon damage is {w.BaseDamage}");
            Console.WriteLine($"Inspected weapon element is {w.Element}");
            Console.WriteLine("--------------------------------------");
            if(leaveThisFalse == false)
            { 
                for (int i = 0; i < equippedItems.Count; i++)
                {
                    if(equippedItems[i] is Weapon ww)
                    {
                        Console.WriteLine($"Equipped weapon name is {ww.Name}");
                        Console.WriteLine($"Equipped weapon damage is {ww.BaseDamage}");
                        Console.WriteLine($"Equipped weapon element is {ww.Element}");
                        Console.WriteLine($"Do you wish to replace {equippedItems[i].Name} with {inspectedItem.Name}");
                    }
                }
            }   
        }
        if(inspectedItem is Armour a)
        {
            Console.WriteLine($"Inspected Armour name is {a.Name}");
            Console.WriteLine($"Inspected Armour defence is {a.Defence}");
            Console.WriteLine($"Inspected Armour attack boost is {a.AttackBoost}");
            Console.WriteLine($"Inspected Armour mana boost is {a.ManaBoost}");
            Console.WriteLine("--------------------------------------");
            for (int i = 0; i < equippedItems.Count; i++)
            {
                if(leaveThisFalse == false)
                {
                    if(equippedItems[i] is Armour aa)
                    {
                        Console.WriteLine($"Equipped Armour name is {aa.Name}");
                        Console.WriteLine($"Equipped Armour Defence is {aa.Defence}");
                        Console.WriteLine($"Equipped Armour attack boost is {aa.AttackBoost}");
                        Console.WriteLine($"Equipped Armour mana boost is {aa.ManaBoost}");
                        Console.WriteLine($"Do you wish to replace {equippedItems[i].Name} with {inspectedItem.Name}");
                    }
                }
            }
        }
        string c = "";
        if(leaveThisFalse == false)
        {    
            Console.WriteLine("1.Yes 2.No");
            c = Console.ReadLine();
            while (c != "1" && c != "2")
            {
                Console.WriteLine("Invalid choice, try again");
                c = Console.ReadLine();
            }
            if(c == "1")
            {
                equipItem(inspectedItem);
            }
        }
        return c;
    }
    
    
    public void starterInventory() //Generates items in inventory which player starts with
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