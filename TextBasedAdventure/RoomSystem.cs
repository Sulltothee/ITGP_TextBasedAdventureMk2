using System;
using System.Collections.Generic;
using System.Text;
using TextBasedAdventure.GameManagers;

namespace TextBasedAdventure
{
    internal class RoomSystem
    {
        public class Room
        {
            //The data and methods of the rooms
            public static Room[] rooms = new Room[] { };

            //The room's name
            public string name = "";

            //The names of the rooms this connects to, used for default move function
            public string[] connectionNames = new string[0];

            //The the associated room indexes of the above names
            public int[] connectionRoomIndexes = new int[0];

            //The room's inventory
            public InventorySystem.Inventory roomInventory = new InventorySystem.Inventory();

            //The index of this room
            public int roomIndex = -1;

            //A description of this room
            public string description = "";

            //allows for easier use of room IDs
            public enum roomNames {Lobby, BasementStairs, Basement, DiningRoom, Kitchen, Lounge, HallStairs, UpperHall, BellTower, Study }

            //Selection allows the choice to be made elsewhere to reduce copied code.
            public virtual void Process(TBAGameManager context, int selection = -1)
            {
                //Collects new input if none has been recieved this turn. otherwise uses the premade input
                string? input = Convert.ToString(selection);
                if (selection < 0)
                {
                    Console.WriteLine("\nWhat would you like to do? \n[1] Move \n[2] View inventory \n[3] Pick up item \n[4] Search the room");
                    input = Console.ReadLine()?.ToUpper();
                }

                //Chooses whether to move between rooms, look at the inventory, pick up an item or search the room
                switch (input)
                {
                    case "1":
                    case "MOVE":
                        Move(context);
                        break;

                    case "2":
                    case "VIEW":
                    case "VIEW INVENTORY":
                    case "INVENTORY":
                        context.ViewInventory();
                        break;

                    case "3":
                    case "PICK UP":
                    case "PICK UP ITEM":
                    case "PICKUP":
                    case "ITEM":
                        PickUpItem(context);
                        break;

                    case "4":
                    case "SEARCH":
                    case "SEARCH ROOM":
                        Search(context);
                        break;

                    default:
                        Console.WriteLine("Unknown input, try again");
                        break;

                }
                
            }

            //Returns a string that communicates the rooms that can be moved to
            public virtual string MovementOptionString()
            {
                string returnString = "";
                for (int i = 0; i < connectionNames.Length; i++)
                {

                    returnString += $"[{i + 1}] {connectionNames[i]} ";
                }

                return returnString;
            }

            public virtual void Move(TBAGameManager context)
            {
                //Get information from the room to describe the options
                Console.WriteLine($"{MovementOptionString()} \nWhere would you like to go?");

                //get and process information about the moving options
                string? input = Console.ReadLine().ToUpper();
                if (input != null)
                {
                    switch (input)
                    {
                        //Moves the player to the new room if they input a number
                        case "1":
                        case "2":
                        case "3":
                        case "4":
                            if (int.TryParse(input, out int inputNumber) && inputNumber <= connectionNames.Length && CheckMovement(--inputNumber))
                            {
                                context.currentRoomIndex = connectionRoomIndexes[inputNumber];
                                return;
                            }
                            break;

                        //Attempts to move the player to the new room if they input its name
                        default:
                            for (int i = 0; i < connectionNames.Length; i++)
                            {
                                if (input == connectionNames[i].ToUpper() && CheckMovement(i))
                                {
                                    context.currentRoomIndex = connectionRoomIndexes[i];
                                    return;
                                }
                            }
                            Console.WriteLine("Unknown Room");
                            return;
                    }
                }
                Console.WriteLine("Invalid Input");
            }

            //Checks if you can move from this room to the one at the index. Don't know if this'll be used
            bool CheckMovement(int otherRoomIndex)
            {
                return true;
            }

            //Picking up an item from this room
            public virtual void PickUpItem(TBAGameManager context)
            {
                //fetch information about revealed items
                Console.WriteLine($"in the room there's {roomInventory.GetInventoryString(true)}");

                //Selects and attempts to pick up an item from the item
                int itemIndex = InventorySystem.Inventory.SelectItem(roomInventory);
                if (itemIndex > -1)
                {
                    if (context.playerInventory.TryPickUp(itemIndex))
                    {
                        roomInventory.DropItem(itemIndex);
                        return;
                    }
                    Console.WriteLine("Your inventory is full");
                }
                Console.WriteLine("Invalid Input");
            }

            //Communicates all the items in the room, some rooms output their fixtures in the overrides
            public virtual void Search(TBAGameManager context)
            {
                for (int i = 0; i < roomInventory.isVisible.Length; i++)
                {
                    roomInventory.isVisible[i] = true;
                }
                Console.WriteLine($"in the room there's {roomInventory.GetInventoryString(false)}");
            }

            //"Activates" the room. every room which can be interacted with is just turned on/ off so this reduces the need to cast
            public virtual void Activate(TBAGameManager context)
            {

            }

        }

        ///The following are the unique classes for each room
        public class Lobby : Room
        {

            public bool lightsOnUpstairs = false;

            public Lobby()
            {
                name = "Lobby";

                roomInventory.TryPickUp(new int[] { 0, 1, 8 });
                roomInventory.isVisible[0] = false; roomInventory.isVisible[1] = false; roomInventory.isVisible[2] = false;

                connectionNames = new string[] { "Hall Stairs", "Lounge", "Dining Room", "Basement Stairs (locked)" };
                connectionRoomIndexes = new int[] { 6, 5, 3, 1 };

                description = "The centre of the floor is tiled in black and white diamonds and a red carpet runs round the edge of the room. An assortment of vases and occasional tables are placed strategically around the room along with a hat stand.\n";
            }

            public override void Activate(TBAGameManager context)
            {
                lightsOnUpstairs = true;
            }

        }

        public class BasementStairs : Room
        {
            public bool doorLocked = true;

            public BasementStairs()
            {
                name = "Basement Stairs";

                connectionNames = new string[] { "Basement", "Lobby" };
                connectionRoomIndexes = new int[] { 2, 0 };

                description = "Bare wooden steps lead down into the area below the house.  A faint but odd smell hints at mold or worse.\n";
            }

            public override void Activate(TBAGameManager context)
            {
                doorLocked = false;
            }
        }

        public class Basement : Room
        {
            bool isBatThere = true;

            public Basement()
            {
                name = "Basement";

                connectionNames = new string[] { "Basement Stairs" };
                connectionRoomIndexes = new int[] { 1 };

                roomInventory.TryPickUp(4);
                roomInventory.isVisible[4] = true;

                description = "Crumbling and dusty boxes are piled in the corners of the basement.  There is a strong smell of damp and guano.";
            }
        }

        public class DiningRoom : Room
        {

            public DiningRoom()
            {
                name = "Dining Room";

                connectionNames = new string[] { "Kitchen", "Lobby" };
                connectionRoomIndexes = new int[] { 4, 0 };

                roomInventory.TryPickUp(9);

                description = "A fine mahogany table and chairs dominates the centre of the room, but the lustre has faded from the varnish and the upholstery seems moth-eaten.";
            }

            public bool fireplaceLit = false;

            public override void Activate(TBAGameManager context)
            {
                fireplaceLit = true;
            }
        }

        public class Kitchen : Room
        {
            public Kitchen()
            {
                name = "Kitchen";

                connectionNames = new string[] { "Dining Room" };
                connectionRoomIndexes = new int[] { 3 };

                roomInventory.TryPickUp(new int[] { 5, 6 });

                description = "Many fine meals may have been cooked here in the past, but it would need a good clean before it would be safe to do so again.";
            }
        }

        public class Lounge : Room
        { 

            public Lounge()
            {
                name = "Lounge";

                connectionNames = new string[] { "Lobby" };
                connectionRoomIndexes = new int[] { 0 };

                roomInventory.TryPickUp(2);

                description = "Heavy drapes cover the windows in this room, and behind them the shutters appear to have been painted closed.";
            }

            public bool fireplaceLit = false;

            public override void Activate(TBAGameManager context)
            {
                fireplaceLit = true;
            }

            /* public override bool Search(ref int playerLife, InventorySystem.Inventory playerInventory)
            {
                if (fireplaceLit) { return base.Search(ref playerLife, playerInventory); }
                else
                {
                    Console.WriteLine(FixtureDescription(playerInventory));
                    return false;
                }
            } */
        }

        public class HallStairs : Room
        {
            public HallStairs()
            {
                name = "Hall Stairs";

                connectionNames = new string[] { "Lobby", "Upper Hall" };
                connectionRoomIndexes = new int[] { 0, 7 };

                description = "A carpeted staircase heads upwards to the first floor of the house.";
            }
        }

        public class UpperHall : Room
        {
            public UpperHall()
            {
                name = "Upper Hall";

                connectionNames = new string[] { "Hall Stairs", "Bell Tower", "Study" };
                connectionRoomIndexes = new int[] { 6, 8, 9 };

                description = "Hanging in the center of this upper room of the house is a huge bronze bell.";
            }
        }

        public class BellTower : Room
        {
            public bool doorLocked = true;

            public BellTower()
            {
                name = "Bell Tower";

                connectionNames = new string[] { "Upper Hall" };
                connectionRoomIndexes = new int[] { 7 };

                description = "Hanging in the center of this upper room of the house is a huge bronze bell.";
            }

            public override void Activate(TBAGameManager context)
            {
                doorLocked = false;
            }
        }

        public class Study : Room
        {
            public bool doorLocked = true;

            public Study()
            {
                name = "Study";

                connectionNames = new string[] { "Upper Hall" };
                connectionRoomIndexes = new int[] { 7 };

                roomInventory.TryPickUp(3);

                description = "Bookshelves line the walls and a large desk is placed between three imposing chairs.  The desk is covered in a mess of old stationary.";
            }

            public override void Activate(TBAGameManager context)
            {
                doorLocked = false;
            }
        }
    }
}
