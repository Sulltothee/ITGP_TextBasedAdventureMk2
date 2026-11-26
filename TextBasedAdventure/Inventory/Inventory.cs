using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure.Inventory
{
    internal class Inventory
    {
        public int[] Quantities { get; set; } = new int[5];
        public int weightLimit { get; set; } = 10;

        public int CheckWeight()
        {
            int weightTotal = 0;
            for (int i = 0; i < Quantities.Length; i++)
            {
                weightTotal += Item.defaultItems[i].weight * Quantities[i];
            }
            return weightTotal;
        }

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

        public bool TryPickUp(int itemID)
        {
            return TryPickUp(new Item(itemID));
        }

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

        public string GetInventoryString(bool displaySelectionNumbers)
        {
            string inventoryString = "";
            int itemNo = 1;
            for (int i = 0; i < Item.defaultItems.Length; i++)
            {
                if (Quantities[i] > 0)
                {
                    if (displaySelectionNumbers)
                    {
                        inventoryString += $"[input {itemNo}] ";
                        itemNo++;
                    }

                    inventoryString += $"{Item.defaultItems[i].name} x[{Quantities[i]}]";
                    if (i != Item.defaultItems.Length - 1)
                    {
                        inventoryString += ", ";
                    }
                }
            }
            if (inventoryString.Length == 0) { return "Nothing"; }

            return inventoryString;
        }
    }
}
