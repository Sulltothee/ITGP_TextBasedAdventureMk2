using System;
using System.Collections.Generic;
using System.Text;
using TextBasedAdventure.GameManagers;
using TextBasedAdventure.InventorySystem;

namespace TextBasedAdventure
{
    internal class RoomSystem
    {
        public class Room
        {
            /// <summary>
            /// The data and methods of the rooms
            /// </summary>
            public static Room[] rooms = new Room[]
            {
                new Lobby(),
                new BasementStairs(),
                new Basement(),
                new DiningRoom(), 
                new Kitchen(),
                new Lounge(),
                new HallStairs(),
                new UpperHall(),
                new BellTower(),
                new Study(),
            };

            /// <summary>
            /// The room's name
            /// </summary>
            public string name { get; internal set; } = "";

            /// <summary>
            /// The names of the rooms this connects to, used for default move function
            /// </summary>
            public string[] connectionNames { get; internal set; } = new string[0];

            /// <summary>
            /// The the associated room indexes of the above names
            /// </summary>
            public int[] connectionRoomIndexes { get; internal set; } = new int[0];

            /// <summary>
            /// The room's inventory
            /// </summary>
            public InventorySystem.Inventory roomInventory { get; internal set; } = new InventorySystem.Inventory();

            /// <summary>
            /// The index of this room
            /// </summary>
            public int roomIndex { get; internal set; } = -1;

            /// <summary>
            /// A description of this room
            /// </summary>
            public string description { get; internal set; } = "";

            /// <summary>
            /// Whether the room has been searched yet
            /// </summary>
            public bool searched { get; internal set; } = false;  

            /// <summary>
            /// Room names in the form of an enum with the same value as their index
            /// </summary>
            public enum roomNames {Lobby, BasementStairs, Basement, DiningRoom, Kitchen, Lounge, HallStairs, UpperHall, BellTower, Study }

            /// <summary>
            /// What happens in this room every "turn". 
            /// </summary>
            /// <param name="selection"> Selection allows the choice to be made elsewhere then processed here to reduce copied code.</param>
            public virtual void Process(string? selection = "")
            {
                //Collects new input if none has been recieved this turn. otherwise uses the premade input
                if (selection == "")
                {
                    Console.WriteLine("You are in the " + name + ". " + description);
                    Console.WriteLine("\nWhat would you like to do? \n[1] Move \n[2] View inventory \n[3] Pick up item \n[4] Search the room\n[5] Check your health\n");
                    selection = Console.ReadLine()?.ToUpper();
                }

                //Chooses whether to move between rooms, look at the inventory, pick up an item or search the room
                switch (selection)
                {
                    case "1":
                    case "MOVE":
                        Move();
                        break;

                    case "2":
                    case "VIEW":
                    case "VIEW INVENTORY":
                    case "INVENTORY":
                        TBAGameManager.GetInstance().ViewInventory();
                        break;

                    case "3":
                    case "PICK UP":
                    case "PICK UP ITEM":
                    case "PICKUP":
                    case "ITEM":
                        PickUpItem();
                        break;

                    case "4":
                    case "SEARCH":
                    case "SEARCH ROOM":
                        Search();
                        break;

                    case "5":
                    case "HEALTH":
                    case "CHECK HEALTH":
                        TBAGameManager.GetInstance().CheckHealth();
                        break;

                    default:
                        Console.WriteLine("\nUnknown input, try again");
                        break;

                }
                
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns>Returns a string that communicates the rooms that can be moved to to the player</returns>
            public virtual string MovementOptionString()
            {
                string returnString = "";
                for (int i = 0; i < connectionNames.Length; i++)
                {
                    returnString += $"[input {i + 1}] {connectionNames[i]} ";
                }

                return returnString;
            }

            /// <summary>
            /// Allows the player to select and move to a room
            /// </summary>
            private void Move()
            {
                //Get information from the room to describe the options
                Console.WriteLine($"\n{MovementOptionString()} \nWhere would you like to go?\n");

                //get and process information about the moving options
                string? input = Console.ReadLine()?.ToUpper();
                if (input != null)
                {
                    switch (input)
                    {
                        //Moves the player to the new room if they input a number
                        case "1":
                        case "2":
                        case "3":
                        case "4":
                            if (int.TryParse(input, out int inputNumber) && inputNumber <= connectionNames.Length)
                            {
                                if (CheckMovement(--inputNumber))
                                {
                                    ChangeRoom(inputNumber);
                                }
                                return;
                            }
                            break;

                        //Attempts to move the player to the new room if they input its name
                        default:
                            for (int i = 0; i < connectionNames.Length; i++)
                            {
                                if (input == connectionNames[i].ToUpper() && CheckMovement(i))
                                {
                                    ChangeRoom(i);
                                    return;
                                }
                            }
                            Console.WriteLine("\nUnknown Room");
                            return;
                    }
                }
                Console.WriteLine("\nInvalid Input");
            }

            //Changing between rooms
            private void ChangeRoom(int newRoomIndex)
            {
                TBAGameManager.GetInstance().currentRoomIndex = connectionRoomIndexes[newRoomIndex];
                Console.Clear();
                Console.WriteLine($"\nYou are now in the {Room.rooms[connectionRoomIndexes[newRoomIndex]].name}");
            }

            //Checks if you can move from this room to the one at the index. Don't know if this'll be used
            private bool CheckMovement(int otherRoomIndex)
            {
                return (CanMoveFrom() && rooms[connectionRoomIndexes[otherRoomIndex]].CanMoveTo());
            }

            /// <summary>
            /// Checks if you can move to this room
            /// </summary>
            public virtual bool CanMoveTo()
            {
                return true;
            }

            /// <summary>
            /// Checks if you can move from this room
            /// </summary>
            public virtual bool CanMoveFrom()
            {
                return true;
            }

            /// <summary>
            /// Allows the player to select and pick up an item from this room
            /// </summary>
            public virtual void PickUpItem()
            {
                //Displays no options if the room's inventory appears empty
                bool inventoryEmpty = true;
                for (int i = 0; i < roomInventory.Quantities.Length && inventoryEmpty; i++)
                {
                    if (roomInventory.Quantities[i] > 0 && !roomInventory.isHidden[i])
                    {
                        inventoryEmpty = false;
                    }
                }
                if (inventoryEmpty)
                {
                    Console.WriteLine("\nThe room appears empty");
                    return;
                }

                //Selects and attempts to pick up an item from the item
                int itemIndex = InventorySystem.Inventory.SelectItem(roomInventory, "\nIn the room there's ");
                if (itemIndex > -1)
                {
                    if (TBAGameManager.GetInstance().playerInventory.TryPickUp(itemIndex))
                    {
                        //Picking up the item
                        Console.WriteLine($"\nyou pick up the {Item.defaultItems[itemIndex].name}");
                        Console.WriteLine("It's " + Item.defaultItems[itemIndex].initialDescription);
                        roomInventory.DropItem(itemIndex);
                        return;
                    }
                    Console.WriteLine("\nYour inventory is full");
                    return;
                }
                Console.WriteLine("\nInvalid Input");
            }

            /// <summary>
            /// Communicates and reveals all the items in the room, some rooms output their fixtures in the overrides
            /// </summary>
            public virtual void Search()
            {

                for (int i = 0; i < roomInventory.isHidden.Length; i++)
                {
                    roomInventory.isHidden[i] = false;
                }

                //Changing the output 
                Console.WriteLine($"\nin the room there's {roomInventory.GetInventoryString(false)}");
                searched = true;
            }

            /// <summary>
            /// Interacts with the room. every room which can be interacted with is just turned on/ off so this reduces the need to cast
            /// </summary>
            public virtual void Activate()
            {

            }

        }

        //The following are the unique classes for each room

        public class Lobby : Room
        {
            public Lobby()
            {
                name = "Lobby";

                roomInventory.TryPickUp(new int[] { (int)Item.ItemNames.Umbrella, (int)Item.ItemNames.HeavyIronKey, (int)Item.ItemNames.WoodenBroom });
                roomInventory.isHidden[(int)Item.ItemNames.HeavyIronKey] = true;;

                connectionNames = new string[] { "Hall Stairs", "Lounge", "Dining Room", "Basement Stairs" };
                connectionRoomIndexes = new int[] {(int)roomNames.HallStairs, (int)roomNames.Lounge, (int)roomNames.DiningRoom, (int)roomNames.BasementStairs };

                description = "The centre of the floor is tiled in black and white diamonds and a red carpet runs round the edge of the room. An assortment of vases and occasional tables are placed strategically around the room along with a hat stand.\n";
            }

        }

        public class BasementStairs : Room
        {
            public BasementStairs()
            {
                name = "Basement Stairs";

                connectionNames = new string[] { "Basement", "Lobby" };
                connectionRoomIndexes = new int[] { (int)roomNames.Basement, (int)roomNames.Lobby };

                description = "Bare wooden steps lead down into the area below the house.  A faint but odd smell hints at mold or worse.\n";
            }

            /// <summary>
            /// Unlocks the door
            /// </summary>
            public bool doorLocked { get; private set; } = true;
            public override void Activate()
            {
                doorLocked = false;
                Console.WriteLine("\nYou unlock the door to the basement stairs");
            }

            /// <summary>
            /// doesn't let you enter the basement stairs if the door is locked
            /// </summary>
            public override bool CanMoveTo()
            {
                if (doorLocked) { Console.WriteLine("\nThe basement door is locked"); }
                return !doorLocked;
            }

            /// <summary>
            /// gives the player the option to hurt themself on the switches
            /// </summary>
            public override void Process(string? selection = "")
            {
                string? input = "";

                //only giving the option to flip the switch if the room's been searched and the switches have been found
                if (searched)
                {
                    //recieving input
                    Console.WriteLine("You are in the " + name + ". " + description);
                    Console.WriteLine("\nWhat would you like to do? \n[1] Move \n[2] View inventory \n[3] Pick up item \n[4] Search the room\n[5] Check your health\n[6] Attempt to flip the switch\n");
                    input = Console.ReadLine()?.ToUpper();


                    if (input == "6" || input == "FLIP" || input == "SWITCH")
                    {
                        //making the player take damage if they attempt to flip the switch while they're off
                        if (!((HallStairs)rooms[(int)roomNames.HallStairs]).lightsOnUpstairs)
                        {
                            Console.WriteLine("\nThe switches shock you sharply");
                            TBAGameManager.GetInstance().TakeDamage(1);
                        }
                        //Allowing the player to flip the switch back if they so please
                        else
                        {
                            rooms[(int)roomNames.HallStairs].Activate();
                        }
                        return;
                    }
                }

                base.Process(input);
            }

            /// <summary>
            /// Describing the switch
            /// </summary>
            public override void Search()
            {
                string switchPos = "Off";
                if (((HallStairs)rooms[(int)roomNames.HallStairs]).lightsOnUpstairs) { switchPos = "On"; }
                Console.WriteLine($"\nA set of large levers connected to unprotected wires is mounted on the wall, beneath a sign that says \"Danger, Electricity\".  The lever marked 'Upstairs' is in the {switchPos} position.");
                base.Search();
            }
        }

        public class Basement : Room
        {
            //Whether the bat is still there (true) or has fled (false)
            bool BatThere = true;

            public Basement()
            {
                name = "Basement";

                connectionNames = new string[] { "Basement Stairs" };
                connectionRoomIndexes = new int[] { (int)roomNames.BasementStairs };

                roomInventory.TryPickUp((int)Item.ItemNames.BellStriker);
                roomInventory.isHidden[4] = true;

                description = "Crumbling and dusty boxes are piled in the corners of the basement.  There is a strong smell of damp and guano.";
            }

            public override void Search()
            {
                //Bat interractions
                if(BatThere)
                {
                    //the bat runs away
                    if (TBAGameManager.GetInstance().playerInventory.Quantities[(int)InventorySystem.Item.ItemNames.CrushedGarlic] > 0)
                    {
                        BatThere = false;
                    }
                    //Making the player take damage
                    else {

                        Console.WriteLine("\nThere is a massive grotesque bat there, it claws at you");
                        TBAGameManager.GetInstance().TakeDamage(1);
                        return;
                    }
                }
                Console.WriteLine("\nThere's sign of a large creature fleeing");
                base.Search();
            }
        }

        public class DiningRoom : Room
        {

            public DiningRoom()
            {
                name = "Dining Room";

                connectionNames = new string[] { "Kitchen", "Lobby" };
                connectionRoomIndexes = new int[] { (int)roomNames.Kitchen, (int)roomNames.Lobby };

                roomInventory.TryPickUp((int)Item.ItemNames.IronPoker);

                description = "A fine mahogany table and chairs dominates the centre of the room, but the lustre has faded from the varnish and the upholstery seems moth-eaten.";
            }

            /// <summary>
            /// lights the fireplace
            /// </summary>
            public bool fireplaceLit { get; private set; } = false;
            public override void Activate()
            {
                fireplaceLit = true;
                Console.WriteLine("\nYou light the fireplace, the room is now adequately lit.");
            }

            /// <summary>
            /// Doesn't let you search the room if the fireplace isn't lit
            /// </summary>
            public override void Search()
            {
                if (fireplaceLit)
                {
                    base.Search();
                }
                else { Console.WriteLine("\nThe fireplace is dim, it's too dark to see anything"); }
            }
        }

        public class Kitchen : Room
        {
            public Kitchen()
            {
                name = "Kitchen";

                connectionNames = new string[] { "Dining Room" };
                connectionRoomIndexes = new int[] { (int)roomNames.DiningRoom };

                roomInventory.TryPickUp(new int[] { (int)Item.ItemNames.Garlic, (int)Item.ItemNames.GarlicPress });
                roomInventory.isHidden[(int)Item.ItemNames.GarlicPress] = true;

                description = "Many fine meals may have been cooked here in the past, but it would need a good clean before it would be safe to do so again.";
            }
        }

        public class Lounge : Room
        { 

            public Lounge()
            {
                name = "Lounge";

                connectionNames = new string[] { "Lobby" };
                connectionRoomIndexes = new int[] { (int)roomNames.Lobby };

                roomInventory.TryPickUp((int)Item.ItemNames.BrassKey);
                roomInventory.isHidden[(int)Item.ItemNames.BrassKey] = true;

                description = "Heavy drapes cover the windows in this room, and behind them the shutters appear to have been painted closed.";
            }

            /// <summary>
            /// lights the fireplace
            /// </summary>
            public bool fireplaceLit { get; private set; } = false;
            public override void Activate()
            {
                fireplaceLit = true;
                Console.WriteLine("\nYou light the fireplace, the room is now adequately lit.");
            }

            /// <summary>
            /// Doesn't let you search the room if the fireplace isn't lit
            /// </summary>
            public override void Search()
            {
                if (fireplaceLit)
                {
                    base.Search();
                }
                else { Console.WriteLine("\nThe fireplace is dim, it's too dark to see anything"); }
            }
        }

        public class HallStairs : Room
        {
            public HallStairs()
            {
                name = "Hall Stairs";

                connectionNames = new string[] { "Lobby", "Upper Hall" };
                connectionRoomIndexes = new int[] { (int)roomNames.Lobby, (int)roomNames.UpperHall };

                description = "A carpeted staircase heads upwards to the first floor of the house.";
            }

            /// <summary>
            /// Turns on the upstairs lights
            /// </summary>
            public bool lightsOnUpstairs { get; private set; } = false;

            public override void Activate()
            {
                //Flipping the switch
                if (!lightsOnUpstairs)
                {
                    lightsOnUpstairs = true;
                    Console.WriteLine("\nyou flip the switch, The lights upstairs are now on");
                }
                else
                {
                    lightsOnUpstairs = false;
                    Console.WriteLine("\nyou flip the switch, The lights upstairs are off again");
                }
            }

            /// <summary>
            /// Doesn't let you move to this room if the lights arent on
            /// </summary>
            public override bool CanMoveTo()
            {
                if (!lightsOnUpstairs) { Console.WriteLine("\nThe lights are off upstairs, you can't go up there"); }
                return lightsOnUpstairs;
            }
        }

        public class UpperHall : Room
        {
            public UpperHall()
            {
                name = "Upper Hall";

                connectionNames = new string[] { "Hall Stairs", "Bell Tower", "Study" };
                connectionRoomIndexes = new int[] { (int)roomNames.HallStairs, (int)roomNames.BellTower, (int)roomNames.Study };

                description = "Hanging in the center of this upper room of the house is a huge bronze bell.";
            }

            
        }

        public class BellTower : Room
        {
            public BellTower()
            {
                name = "Bell Tower";

                connectionNames = new string[] { "Upper Hall" };
                connectionRoomIndexes = new int[] { (int)roomNames.UpperHall };

                description = "Hanging in the center of this upper room of the house is a huge bronze bell.";
            }

            /// <summary>
            /// Unlocks the door
            /// </summary>
            public bool doorLocked { get; private set; } = true;
            public override void Activate()
            {
                doorLocked = false;
                Console.WriteLine("\nYou unlock the door to the bell tower");
            }

            /// <summary>
            /// doesn't let you enter the Bell tower if the door is locked
            /// </summary>
            public override bool CanMoveTo()
            {
                if (doorLocked) { Console.WriteLine("\nThe bell tower door is locked"); }
                return !doorLocked;
            }
        }

        public class Study : Room
        {
            public Study()
            {
                name = "Study";

                connectionNames = new string[] { "Upper Hall" };
                connectionRoomIndexes = new int[] { (int)roomNames.UpperHall };

                roomInventory.TryPickUp((int)Item.ItemNames.SilverKey);
                roomInventory.isHidden[(int)Item.ItemNames.SilverKey] = true;

                description = "Bookshelves line the walls and a large desk is placed between three imposing chairs.  The desk is covered in a mess of old stationary.";
            }

            /// <summary>
            /// Unlocks the door
            /// </summary>
            public bool doorLocked { get; private set; } = true;
            public override void Activate()
            {
                doorLocked = false;
                Console.WriteLine("\nYou unlock the door to the study");
            }

            /// <summary>
            /// doesn't let you enter the study if the door is locked
            /// </summary>
            public override bool CanMoveTo()
            {
                if (doorLocked) { Console.WriteLine("\nThe study door is locked"); }
                return !doorLocked;
            }
        }
    }
}
