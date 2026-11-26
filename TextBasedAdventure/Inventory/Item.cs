using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure.Inventory
{
    internal class Item
    {
        public string name { get; private set; }
        public int weight { get; private set; } = 0;
        public int itemID { get; private set; } = -1;

        //Constructors
        public Item(string Name, int Weight, int ItemID)
        {
            name = Name;
            weight = Weight;
            itemID = ItemID;
        }
        public Item(int itemID)
        {
            name = defaultItems[itemID].name;
            weight = defaultItems[itemID].weight;
            this.itemID = defaultItems[itemID].itemID;
        }

        //The statistics used for the items used
        public static Item[] defaultItems = { new Item("Umbrella", 2, 0), new Item("Heavy Iron Key", 1, 1), new Item("Bell Striker", 8, 2), new Item("Wooden Broom", 5, 3), new Item("Iron Poker", 5, 4) };

        //Gets and sets
        public string SetName(string newName) { string oldName = name; name = newName; return oldName; }
        public int SetWeight(int newWeight) { int oldWeight = weight; weight = newWeight; return oldWeight; }
        public int SetID(int newID) { int oldID = itemID; itemID = newID; return oldID; }
    }
}
