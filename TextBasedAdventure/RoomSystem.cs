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

        }
    }
}
