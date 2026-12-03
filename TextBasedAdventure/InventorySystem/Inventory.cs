using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace TextBasedAdventure.InventorySystem
{
    internal class Inventory
    {
        /// <summary>
        /// how many of the corresponding item ID is in the inventory
        /// </summary>
        public int[] Quantities { get; set; } = new int[10];

        /// <summary>
        /// Whether the item at the index is visible/found
        /// </summary>
        public bool[] isHidden { get; private set; } = new bool[10];

        /// <summary>
        /// The maximum weight the inventoy can contain (kg)
        /// </summary>
        public int weightLimit { get; set; } = 10;

        /// <summary>
        /// returns the total weight of the inventory
        /// </summary>
        public float CheckWeight()
        {
            float weightTotal = 0;
            for (int i = 0; i < Quantities.Length; i++)
            {
                weightTotal += Item.defaultItems[i].weight * Quantities[i];
            }
            return weightTotal;
        }

        /// <summary>
        /// Picks up the given item if it's within the weight limit
        /// </summary>
        /// <returns> whether the item could be picked up</returns>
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
        /// <summary>
        /// tries to pick up multiple of the same item until it can't or the amount is reached
        /// </summary>
        ///<returns> whether all of the items could be picked up</returns>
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

        /// <summary>
        /// picks up the item based on ID
        /// </summary>
        /// <returns> whether the item could be picked up</returns>
        public bool TryPickUp(int itemID)
        {
            return TryPickUp(new Item(itemID));
        }

        /// <summary>
        /// Picks up multiple item IDs. If all can't be picked up none are
        /// </summary>
        /// <returns> whether all of the items could be picked up</returns>
        public bool TryPickUp(int[] itemIDs)
        {
            for (int i = 0; i < itemIDs.Length; i++)
            {
                if (!TryPickUp(itemIDs[i]))
                {
                    for (int k = i-1; k > -1; k--)
                    {
                        DropItem(itemIDs[k]);
                    }
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Picks up the item without checking the weight limits
        /// </summary>
        public void PickUp(int itemID)
        {
            Quantities[itemID]++;
        }

        /// <summary>
        /// Drops the item if there's at least one in the inventory
        /// </summary>
        public Item? DropItem(int itemID)
        {
            if (Quantities[itemID] > 0)
            {
                Quantities[itemID]--;
                return Item.defaultItems[itemID];
            }
            return null;
        }

        /// <summary>
        /// Drops the item with the given name
        /// </summary>
        public Item? DropItem(string itemName)
        {
            for (int i = 0; i < Item.defaultItems.Length; i++)
            {
                if (Item.defaultItems[i].name == itemName)
                {
                    return DropItem(i);
                }
            }

            return null;
        }

        /// <summary>
        /// Returns the contents of the inventory listed out in a string. 
        /// </summary>
        /// <param name="displaySelectionNumbers">Whether the string should contain numbers that indicate how to select that item (true = [input 1] Umbrella, false = Umbrella)</param>
        public string GetInventoryString(bool displaySelectionNumbers)
        {
            //the string added to before being returned
            string inventoryString = "";

            //the number of currently "had" items 
            int itemNo = 1;

            for (int i = 0; i < Item.defaultItems.Length; i++)
            {
                //Skips over items with 0 of them in the inventory or that are hidden
                if (Quantities[i] > 0 && !isHidden[i])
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
            if (inventoryString.Length == 0) { return "no items"; }

            return inventoryString;
        }

        /// <summary>
        /// This function allows the player to select an item from 'inventory'. returns the item ID or -1 if it's an invalid selection/ the inventory has no items of that type
        /// </summary>
        /// <param name="inventory">the inventory to be selected from</param>
        /// <param name="preambleText">the text before displaying the items that can be chosen from</param>
        public static int SelectItem(Inventory inventory, string preambleText)
        {
            //Prompting and recieving the players input
            Console.WriteLine(preambleText + inventory.GetInventoryString(true));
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
                    if (inventory.Quantities[i] > 0 && !inventory.isHidden[i])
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
            int returnedInt = -1;
            switch (input)
            {
                case "UMBRELLA":
                    returnedInt = 0;
                    break;

                case "HEAVY IRON KEY":
                    returnedInt = 1;
                    break;

                case "BRASS KEY":
                    returnedInt = 2;
                    break;

                case "SILVER KEY":
                    returnedInt = 3;
                    break;

                case "BELL STRIKER":
                    returnedInt = 4;
                    break;

                case "GARLIC":
                    returnedInt = 5;
                    break;

                case "GARLIC PRESS":
                    returnedInt = 6;
                    break;

                case "CRUSHED GARLIC":
                    returnedInt = 7;
                    break;

                case "WOODEN BROOM":
                    returnedInt = 8;
                    break;

                case "IRON POKER":
                    returnedInt = 9;
                    break;

            }
            if (returnedInt > -1 && inventory.Quantities[returnedInt] > 0) { return returnedInt; }
            return -1;
        }
    }
}
