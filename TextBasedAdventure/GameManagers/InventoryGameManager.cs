using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure.GameManagers
{
    //The game manager for the inventory manager interrim. allows for easier testing if adjustments are made
    internal class InventoryGameManager
    {
        private static InventoryGameManager? instance;

        public static InventoryGameManager GetInstance()
        {
            if (instance == null)
            {
                instance = new InventoryGameManager();
            }
            return instance;
        }

        public void Play()
        {
            //Instantiating the player and room's inventories
            InventorySystem.Inventory playerInventory = new InventorySystem.Inventory();
            InventorySystem.Inventory roomInventory = new InventorySystem.Inventory();

            //Setting values and filling the room's inventory
            roomInventory.weightLimit = -1;

            roomInventory.TryPickUp(new InventorySystem.Item(0), 2);
            roomInventory.TryPickUp(new InventorySystem.Item(1), 5);
            roomInventory.TryPickUp(new InventorySystem.Item(2), 1);
            roomInventory.TryPickUp(new InventorySystem.Item(3), 2);
            roomInventory.TryPickUp(new InventorySystem.Item(4), 4);

            //Game loop
            bool playing = true;
            while (playing)
            {
                //Recieving and processing player for what to do with the inventory
                Console.WriteLine($"in the room theres {roomInventory.GetInventoryString(false)} \nyou can: \n [1]: pick up an item, [2]: view your inventory, [3]: see how heavy your inventory is ,[4] drop an item\n");
                string? input = Console.ReadLine();
                if (input != null)
                {
                    input = input.ToUpper();

                    switch (input)
                    {
                        //Picking up an item from the room
                        case "1":
                        case "PICK":
                        case "PICK UP":
                        case "PICK UP ITEM":
                            int itemID = InventorySystem.Inventory.SelectItem(roomInventory);
                            if (itemID >= 0 && roomInventory.Quantities[itemID] > 0)
                            {
                                if (playerInventory.TryPickUp(itemID))
                                {
                                    roomInventory.DropItem(itemID);
                                    Console.WriteLine($"You picked up the {InventorySystem.Item.defaultItems[itemID].name}");
                                }
                                else
                                {
                                    Console.WriteLine("You can't pick that up, it's too heavy");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Item not found");
                            }
                            break;

                        //Viewing the player's inventoy
                        case "2":
                        case "VIEW":
                        case "VIEW INVENTORY":
                        case "INVENTORY":
                            Console.WriteLine(playerInventory.GetInventoryString(false));
                            break;

                        //Checking the player's inventory weight
                        case "3":
                        case "WEIGHT":
                        case "CHECK WEIGHT":
                            Console.WriteLine($"{playerInventory.CheckWeight()}kg / 10kg");
                            break;

                        //Dropping an item from the player's inventory
                        case "4":
                        case "DROP":
                        case "DROP ITEM":
                            itemID = InventorySystem.Inventory.SelectItem(playerInventory);
                            if (itemID >= 0)
                            {
                                if (playerInventory.DropItem(itemID).itemID < 0)
                                {
                                    Console.WriteLine("You don't have that item");
                                }
                                else
                                {
                                    roomInventory.TryPickUp(itemID);
                                    Console.WriteLine($"You dropped the {InventorySystem.Item.defaultItems[itemID].itemID}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Item not found");
                            }
                            break;

                        default:
                            Console.WriteLine("Unknown input, try again");
                            break;

                    }

                    Console.Write("\n\n");
                }
            }

        }
    }
}
