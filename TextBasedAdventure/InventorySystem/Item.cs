using System;
using System.Collections.Generic;
using System.Text;
using TextBasedAdventure.GameManagers;

namespace TextBasedAdventure.InventorySystem
{
    internal class Item
    {
        //the name of the item
        public string name { get; private set; }

        //the weight of the item
        public float weight { get; private set; } = 0;

        // the id of the item (only used in backend)
        public int itemID { get; private set; } = -1;

        //Descriptors of the item
        public string initialDescription;
        public string examinedDescription;

        //Constructors
        public Item(string Name, float Weight, int ItemID, string InitialDescription = "", string ExaminedDescription = "")
        {
            name = Name;
            weight = Weight;
            itemID = ItemID;
            initialDescription = InitialDescription;
            examinedDescription = ExaminedDescription;
        }
        public Item(int itemID)
        {
            name = defaultItems[itemID].name;
            weight = defaultItems[itemID].weight;
            itemID = defaultItems[itemID].itemID;
            initialDescription = defaultItems[itemID].initialDescription;
            examinedDescription = defaultItems[itemID].initialDescription;
        }

        //The statistics used for the items used
        public static Item[] defaultItems = {
                new Item("Umbrella", 2 ,0, "A large, black umbrella." , "The fabric shows plenty of wear but is also covered in dust and cobwebs." ),
                new Item("Heavy Iron Key", 1, 1, "A heavy key, made of iron.", "This key is large and quite rusty.  It looks very utilitarian and may open an unglamourous part of the house." ),
                new Item("Brass Key", 0.8f, 2, "A sturdy key, made of brass.","This key is compact and strong, the wear on the shaft suggests regular use.  A book is engraved on the bow."),
                new Item("Silver Key", 0.5f, 3, "A fine key, made of silver.","This key is small, delicate but quite tarnished.  A bell is embossed on the bow." ),
                new Item("Bell Striker", 8,4, "A heavy round weight on a thick rope.","A heavy lead weight shows signs of being repeatedly struck against another object,  A loop on the end of the rope indicates it is meant to hang from something."),
                new Item("Garlic",0.1f,5,"A bulb of garlic.","Suprisingly fresh."),
                new GarlicPress(),
                new Item("Crushed Garlic", 0.1f,7,"A pungent oily substance suitable for cooking or fending off vampires.","A pungent oily substance suitable for cooking or fending off vampires."),
                new Item("Wooden Broom", 5, 8,"A servicable wooden broom for sweeping floors.","A servicable wooden broom for sweeping floors."),
                new Item("Iron Poker", 5,9,"A heavy iron poker.", "The tip is coated with ash.") };

        //Set Methods. returns the previous value
        public string SetName(string newName) { string oldName = name; name = newName; return oldName; }
        public float SetWeight(int newWeight) { float oldWeight = weight; weight = newWeight; return oldWeight; }
        public int SetID(int newID) { int oldID = itemID; itemID = newID; return oldID; }

        //Uses the item, doesn't do anything by default
        public virtual void Use(TBAGameManager context)
        {
            Console.WriteLine("Nothing happened");
        }

        //outputs the examined description of the item
        public virtual void Inspect(TBAGameManager context)
        {
            Console.WriteLine(examinedDescription);
        }
    }

    //Subclasses for items with ways to use them
    internal class GarlicPress : Item
    {
        public GarlicPress() : base("Garlic Press", 2,6 ,"A kitchen implement.","Commonly used for recipes requiring crushed herbs.")
        { }

        public override void Use(TBAGameManager context)
        {
            
        }

    }
}
