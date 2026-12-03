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

        //allows for easier use of item IDs
        public enum ItemNames
        {
            Umbrella, HeavyIronKey, BrassKey, SilverKey, BellStriker, Garlic, GarlicPress, CrushedGarlic, WoodenBroom, IronPoker
        }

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
            this.itemID = defaultItems[itemID].itemID;
            initialDescription = defaultItems[itemID].initialDescription;
            examinedDescription = defaultItems[itemID].initialDescription;
        }

        //The statistics used for the items used
        public static Item[] defaultItems = {
                new Item("Umbrella", 2 ,0, "A large, black umbrella." , "The fabric shows plenty of wear but is also covered in dust and cobwebs." ),
                new HeavyIronKey(),
                new BrassKey(),
                new SilverKey(),
                new BellStriker(),
                new Garlic(),
                new GarlicPress(),
                new Item("Crushed Garlic", 0.1f,7,"A pungent oily substance suitable for cooking or fending off vampires.","A pungent oily substance suitable for cooking or fending off vampires."),
                new WoodenBroom(),
                new HeavyIronPoker() };

        //Set Methods. returns the previous value
        public string SetName(string newName) { string oldName = name; name = newName; return oldName; }
        public float SetWeight(int newWeight) { float oldWeight = weight; weight = newWeight; return oldWeight; }
        public int SetID(int newID) { int oldID = itemID; itemID = newID; return oldID; }

        //Uses the item, doesn't do anything by default, return value is true if the item should be disposed of
        public virtual bool Use(TBAGameManager context)
        {
            Console.WriteLine("\nNothing happened");
            return false;
        }

        //outputs the examined description of the item
        public virtual void Inspect(TBAGameManager context)
        {
            Console.WriteLine(examinedDescription);
        }
    }

    //Subclasses for items with ways to use them
    internal class HeavyIronKey : Item
    {
        public HeavyIronKey() : base("Heavy Iron Key", 1, 1, "A heavy key, made of iron.", "This key is large and quite rusty.  It looks very utilitarian and may open an unglamourous part of the house.")
        {

        }

        //Unlocking the door to the basement
        public override bool Use(TBAGameManager context)
        {
            if(context.currentRoomIndex == (int)RoomSystem.Room.roomNames.Lobby)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.BasementStairs].Activate(context);
                return true;
            }
            return base.Use(context);
        }
    }

    internal class BrassKey : Item
    {
        public BrassKey() : base("Brass Key", 0.8f, 2, "A sturdy key, made of brass.", "This key is compact and strong, the wear on the shaft suggests regular use.  A book is engraved on the bow.")
        {

        }

        //Unlocking the door to the Study
        public override bool Use(TBAGameManager context)
        {
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.UpperHall)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.Study].Activate(context);
                return true;
            }
            return base.Use(context);
        }
    }

    internal class SilverKey : Item
    {
        public SilverKey() : base("Silver Key", 0.5f, 3, "A fine key, made of silver.", "This key is small, delicate but quite tarnished.  A bell is embossed on the bow.")
        {

        }

        //Unlocking the door to the bell tower
        public override bool Use(TBAGameManager context)
        {
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.UpperHall)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.BellTower].Activate(context);
                return true;
            }
            return base.Use(context);
        }
    }

    internal class BellStriker : Item
    {
        public BellStriker() : base("Bell Striker", 8, 4, "A heavy round weight on a thick rope.", "A heavy lead weight shows signs of being repeatedly struck against another object,  A loop on the end of the rope indicates it is meant to hang from something.")
        {

        }

        public override bool Use(TBAGameManager context)
        {
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.BellTower)
            {
                //Winning the game
                Console.WriteLine("\nYou strike the bell, it rings loud and clear. you have won");
                context.playing = false;
                return true;
            }
            return base.Use(context);
        }
    }

    internal class Garlic : Item
    {
        public Garlic() : base("Garlic", 0.1f, 5, "A bulb of garlic.", "Suprisingly fresh.")
        {

        }

        public override bool Use(TBAGameManager context)
        {
            //Converting the garlic to crushed garlic if you have the garlic press
            Inventory playerInventory = context.playerInventory;
            if (playerInventory.Quantities[(int)ItemNames.GarlicPress] > 0)
            {
                Console.WriteLine("\nYou crush the garlic with the garlic press, transforming it into crushed garlic");
                playerInventory.PickUp((int)ItemNames.CrushedGarlic);
                return true;
            }
            return base.Use(context);
        }
    }

    internal class GarlicPress : Item
    {
        public GarlicPress() : base("Garlic Press", 2,6 ,"A kitchen implement.","Commonly used for recipes requiring crushed herbs.")
        { }

        public override bool Use(TBAGameManager context)
        {
            //Converting the garlic to crushed garlic if you have the garlic
            Inventory playerInventory = context.playerInventory;
            if (playerInventory.Quantities[(int)ItemNames.Garlic] > 0)
            {
                Console.Write("\nYou use the garlic press to crush the garlic, you now have crushed garlic");
                playerInventory.PickUp((int)ItemNames.CrushedGarlic);
                playerInventory.Quantities[(int)ItemNames.Garlic]--;
                return false;
            }
            return base.Use(context);
        }

    }

    internal class WoodenBroom : Item
    {
        public WoodenBroom() : base("Wooden Broom", 5, 8, "A servicable wooden broom for sweeping floors.", "A servicable wooden broom for sweeping floors.")
        {

        }

        public override bool Use(TBAGameManager context)
        {
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.BasementStairs)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.HallStairs].Activate(context);
                return true;
            }
            return base.Use(context);
        }
    }

    internal class HeavyIronPoker : Item
    {
        public HeavyIronPoker() : base("Iron Poker", 5, 9, "A heavy iron poker.", "The tip is coated with ash.")
        {

        }

        public override bool Use(TBAGameManager context)
        {
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.DiningRoom)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.DiningRoom].Activate(context);
                return false;
            }
            if (context.currentRoomIndex == (int)RoomSystem.Room.roomNames.Lounge)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.Lounge].Activate(context);
                return false;
            }
            return base.Use(context);
        }
    }
}
