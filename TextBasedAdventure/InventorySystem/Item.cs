using System;
using System.Collections.Generic;
using System.Text;
using TextBasedAdventure.GameManagers;

namespace TextBasedAdventure.InventorySystem
{
    internal class Item
    {
        /// <summary>
        /// the name of the item
        /// </summary>
        public string name { get; private set; }

        /// <summary>
        /// the weight of the item (kg)
        /// </summary>
        public float weight { get; private set; } = 0;

        /// <summary>
        /// the id of the item (only used in backend)
        /// </summary>
        public int itemID { get; private set; } = -1;

        /// <summary>
        ///Description of the item when picked up
        /// </summary>
        public string initialDescription { get; private set; }

        /// <summary>
        /// Description of the item when examined
        /// </summary>
        public string examinedDescription { get; private set; }

        /// <summary>
        ///Item names with their associated index value
        /// </summary>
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

        /// <summary>
        /// The statistics used for the items
        /// </summary>
        public static Item[] defaultItems = {
                new Item("Umbrella", 2 ,0, "a large, black umbrella." , "The fabric shows plenty of wear but is also covered in dust and cobwebs." ),
                new HeavyIronKey(),
                new BrassKey(),
                new SilverKey(),
                new BellStriker(),
                new Garlic(),
                new GarlicPress(),
                new Item("Crushed Garlic", 0.1f,7,"a pungent oily substance suitable for cooking or fending off vampires.","A pungent oily substance suitable for cooking or fending off vampires."),
                new WoodenBroom(),
                new HeavyIronPoker() };

        //Set Methods. returns the previous value
        public string SetName(string newName) { string oldName = name; name = newName; return oldName; }
        public float SetWeight(int newWeight) { float oldWeight = weight; weight = newWeight; return oldWeight; }
        public int SetID(int newID) { int oldID = itemID; itemID = newID; return oldID; }

        /// <summary>
        /// Uses the item, doesn't do anything by default
        /// </summary>
        /// <returns>return value is true if the item should be disposed of</returns>
        public virtual bool Use()
        {
            Console.WriteLine("\nNothing happened");
            return false;
        }

        /// <summary>
        /// outputs the examined description of the item
        /// </summary>
        public virtual void Inspect()
        {
            Console.WriteLine("\n" + examinedDescription);
        }
    }

    //Subclasses for items with ways to use them
    internal class HeavyIronKey : Item
    {
        public HeavyIronKey() : base("Heavy Iron Key", 1, 1, "a heavy key, made of iron.", "This key is large and quite rusty.  It looks very utilitarian and may open an unglamourous part of the house.")
        {

        }

        /// <summary>
        /// Unlocking the door to the basement
        /// </summary>
        public override bool Use()
        {
            if(TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.Lobby)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.BasementStairs].Activate();
                return true;
            }
            return base.Use();
        }
    }

    internal class BrassKey : Item
    {
        public BrassKey() : base("Brass Key", 0.8f, 2, "a sturdy key, made of brass.", "This key is compact and strong, the wear on the shaft suggests regular use.  A book is engraved on the bow.")
        {

        }

        /// <summary>
        /// Unlocking the door to the Study
        /// </summary>
        public override bool Use()
        {
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.UpperHall)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.Study].Activate();
                return true;
            }
            return base.Use();
        }
    }

    internal class SilverKey : Item
    {
        public SilverKey() : base("Silver Key", 0.5f, 3, "a fine key, made of silver.", "This key is small, delicate but quite tarnished.  A bell is embossed on the bow.")
        {

        }

        /// <summary>
        /// Unlocking the door to the bell tower
        /// </summary>
        public override bool Use()
        {
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.UpperHall)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.BellTower].Activate();
                return true;
            }
            return base.Use();
        }
    }

    internal class BellStriker : Item
    {
        public BellStriker() : base("Bell Striker", 8, 4, "a heavy round weight on a thick rope.", "A heavy lead weight shows signs of being repeatedly struck against another object,  A loop on the end of the rope indicates it is meant to hang from something.")
        {

        }

        /// <summary>
        /// Ringing the bell
        /// </summary>
        public override bool Use()
        {
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.BellTower)
            {
                //Winning the game
                Console.WriteLine("\nYou strike the bell, it rings loud and clear. you have won");
                TBAGameManager.GetInstance().playing = false;
                return true;
            }
            return base.Use();
        }
    }

    internal class Garlic : Item
    {
        public Garlic() : base("Garlic", 0.1f, 5, "a bulb of garlic.", "Suprisingly fresh.")
        {

        }

        /// <summary>
        /// Crushing the garlic
        /// </summary>
        public override bool Use()
        {
            //Converting the garlic to crushed garlic if you have the garlic press
            Inventory playerInventory = TBAGameManager.GetInstance().playerInventory;
            if (playerInventory.Quantities[(int)ItemNames.GarlicPress] > 0)
            {
                Console.WriteLine("\nYou crush the garlic with the garlic press, transforming it into crushed garlic");
                playerInventory.PickUp((int)ItemNames.CrushedGarlic);
                return true;
            }
            return base.Use();
        }
    }

    internal class GarlicPress : Item
    {
        public GarlicPress() : base("Garlic Press", 2,6 ,"a kitchen implement.","Commonly used for recipes requiring crushed herbs.")
        { }

        /// <summary>
        /// Crushing the garlic
        /// </summary>
        public override bool Use()
        {
            //Converting the garlic to crushed garlic if you have the garlic
            Inventory playerInventory = TBAGameManager.GetInstance().playerInventory;
            if (playerInventory.Quantities[(int)ItemNames.Garlic] > 0)
            {
                Console.Write("\nYou use the garlic press to crush the garlic, you now have crushed garlic");
                playerInventory.PickUp((int)ItemNames.CrushedGarlic);
                playerInventory.Quantities[(int)ItemNames.Garlic]--;
                return false;
            }
            return base.Use();
        }

    }

    internal class WoodenBroom : Item
    {
        public WoodenBroom() : base("Wooden Broom", 5, 8, "a servicable wooden broom for sweeping floors.", "A servicable wooden broom for sweeping floors.")
        {

        }

        /// <summary>
        /// Flipping the basement stairs switch
        /// </summary>
        public override bool Use()
        {
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.BasementStairs)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.HallStairs].Activate();
                return false;
            }
            return base.Use();
        }
    }

    internal class HeavyIronPoker : Item
    {
        public HeavyIronPoker() : base("Iron Poker", 5, 9, "a heavy iron poker.", "The tip is coated with ash.")
        {

        }

        /// <summary>
        /// Lighting the fire in the Dining room/ lounge
        /// </summary>
        public override bool Use()
        {
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.DiningRoom)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.DiningRoom].Activate();
                return false;
            }
            if (TBAGameManager.GetInstance().currentRoomIndex == (int)RoomSystem.Room.roomNames.Lounge)
            {
                RoomSystem.Room.rooms[(int)RoomSystem.Room.roomNames.Lounge].Activate();
                return false;
            }
            return base.Use();
        }
    }
}
