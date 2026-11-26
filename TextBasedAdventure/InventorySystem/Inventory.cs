using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure.InventorySystem
{
    internal class Inventory
    {
        //how many of the corresponding item ID is in the inventory
        public int[] Quantities { get; set; } = new int[5];

        //The maximum weight the inventoy can contain
        public int weightLimit { get; set; } = 10;

        //returns the total weight of the inventory
        public int CheckWeight()
        {
            int weightTotal = 0;
            for (int i = 0; i < Quantities.Length; i++)
            {
                weightTotal += Item.defaultItems[i].weight * Quantities[i];
            }
            return weightTotal;
        }

        //Picks up the given item if it's within the weight limit
        public bool TryPickUp(Item item)
        {
            if (CheckWeight() + item.weight <= weightLimit || weightLimit < 0)
            {
                int itemID = item.itemID;
                Quantities[itemID]++;

                return true;
            }
            return false;
        }
        //picks up multiple of the same item
        public bool TryPickUp(Item item, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                if (!TryPickUp(item))
                {
                    return false;
                }
            }
            return true;
        }
        //picks up the item based on ID
        public bool TryPickUp(int itemID)
        {
            return TryPickUp(new Item(itemID));
        }

        //Drops the item if there's at least one in the inventory
        public Item DropItem(int itemID)
        {
            if (Quantities[itemID] > 0)
            {
                Quantities[itemID]--;
                return Item.defaultItems[itemID];
            }
            return new Item("", -1, -1);
        }

        public Item DropItem(string itemName)
        {
            for (int i = 0; i < Item.defaultItems.Length; i++)
            {
                if (Item.defaultItems[i].name == itemName)
                {
                    return DropItem(i);
                }
            }

            return new Item("", -1, -1);
        }

        //Returns the contents of the inventory listed out in a string. 
        public string GetInventoryString(bool displaySelectionNumbers)
        {
            //the string added to before being returned
            string inventoryString = "";

            //the number of currently "had" items 
            int itemNo = 1;

            for (int i = 0; i < Item.defaultItems.Length; i++)
            {
                //Skips over items with 0 of them in the inventory
                if (Quantities[i] > 0)
                {
                    //Adds an input indicator to show the player what to input to select the item. only used when selecting items
                    if (displaySelectionNumbers)
                    {
                        inventoryString += $"[input {itemNo}] ";
                        itemNo++;
                    }

                    //Adding the item to the list of items
                    inventoryString += $"{Item.defaultItems[i].name} x[{Quantities[i]}]";
                    if (i != Item.defaultItems.Length - 1)
                    {
                        inventoryString += ", ";
                    }
                }
            }
            //Returns "Nothing" if the inventory is empty
            if (inventoryString.Length == 0) { return "Nothing"; }

            return inventoryString;
        }

        //This function allows the player to select an item from 'inventory'. returns the item ID or -1 if it's an invalid selection
        public static int SelectItem(Inventory inventory)
        {
            //Prompting and recieving the players input
            Console.WriteLine("\n" + inventory.GetInventoryString(true));
            Console.WriteLine("Select an item by number or name\n");

            string? input = Console.ReadLine();
            if (input == null) { return -1; }

            //if the input is a number
            if (int.TryParse(input, out int intInput) && intInput > 0)
            {
                //looping through the quantities to check which item corresponds to the inputted number (inputting 1 gets the first item with quantity > 0)
                int foundItems = 0;
                for (int i = 0; i < inventory.Quantities.Length; i++)
                {
                    if (inventory.Quantities[i] > 0)
                    {
                        foundItems++;
                        if (foundItems == intInput)
                        {
                            return i;
                        }
                    }
                }

                return -1;
            }

            //if the input is a word, returns the corresponding item ID for the inputted item name (returns -1 if it's not an item name)
            input = input.ToUpper();
            switch (input)
            {
                case "1":
                case "UMBRELLA":
                    return 0;

                case "2":
                case "HEAVY IRON KEY":
                    return 1;

                case "3":
                case "BELL STRIKER":
                    return 2;

                case "4":
                case "WOODEN BROOM":
                    return 3;

                case "5":
                case "IRON POKER":
                    return 4;

            }
            return -1;
        }
    }
}
