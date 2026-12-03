using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using TextBasedAdventure.InventorySystem;
using static TextBasedAdventure.RoomSystem;

namespace TextBasedAdventure.GameManagers
{
    /// <summary>
    /// The game manager for the text based adventure (abbreviated to TBA)
    /// </summary>
    internal class TBAGameManager
    {
        /// <summary>
        /// The instance
        /// </summary>
        private static TBAGameManager? instance;

        /// <summary>
        /// Gets the instance of this singleton
        /// </summary>
        public static TBAGameManager GetInstance()
        {
            if(instance == null)
            {
                instance = new TBAGameManager();
            }
            return instance;
        }

        /// <summary>
        /// Which room id the player is currently occupying
        /// </summary>
        public int currentRoomIndex { get; internal set; } = 0;
        /// <summary>
        /// the player's inventory
        /// </summary>
        public InventorySystem.Inventory playerInventory { get; private set; } = new InventorySystem.Inventory();
        /// <summary>
        /// the amount of life the player currently has (3 is full, 0 death)
        /// </summary>
        public int playerLife { get; private set; } = 3;

        /// <summary>
        /// While this is true the game continues
        /// </summary>
        public bool playing { get; internal set; } = true;

        /// <summary>
        ///The game loop
        /// </summary>
        public void Play()
        {
            while (playing)
            {
                //Makes the current room do its turn by turn activities
                RoomSystem.Room.rooms[currentRoomIndex].Process();
                Console.Write("\n\n");
            }
        }

        /// <summary>
        ///lets the player access information about their inventory
        /// </summary>
        public void ViewInventory()
        {
            //Displays no options if the player's inventory is empty
            if (playerInventory.CheckWeight() <= 0)
            {
                Console.WriteLine("\nYour inventory is empty"); return;
            }

            //Outputs the weight
            Console.WriteLine($"\nYou're inventory weighs {playerInventory.CheckWeight()}kg / {playerInventory.weightLimit}kg");

            //Allows the player to select an item from their inventory
            int itemIndex = InventorySystem.Inventory.SelectItem(playerInventory, "\nIn your inventory there's ");

            //returns if the item selection is invalid
            if (itemIndex < 0) { Console.WriteLine("\nInvalid selection"); return; }

            //Decide whether to use, inspect or drop the selected item
            Console.WriteLine($"\nyou have selected the {InventorySystem.Item.defaultItems[itemIndex].name} \nwould you like to: \n[1] Use it, [2] Inspect it, [3] Drop it\n");
            string? input = Console.ReadLine()?.ToUpper();
            if (input != null)
            {
                switch (input)
                {
                    //Using the item
                    case "1":
                    case "USE IT":
                    case "USE":
                        if (InventorySystem.Item.defaultItems[itemIndex].Use())
                        {
                            playerInventory.Quantities[itemIndex]--;
                        }
                        break;

                    //Inspecting the item
                    case "2":
                    case "INSPECT":
                    case "INSPECT ITEM":
                        InventorySystem.Item.defaultItems[itemIndex].Inspect();
                        break;

                    //Dropping the item
                    case "3":
                    case "DROP":
                    case "DROP ITEM":
                        playerDropItem(itemIndex);
                        break;

                    default:
                        Console.WriteLine("Unknown input");
                        break;
                }
            }
        }
        /// <summary>
        ///Makes the player drop an item
        /// </summary>
        public void playerDropItem(int itemIndex)
        {
            Console.WriteLine($"\nYou drop the {Item.defaultItems[itemIndex].name}");
            playerInventory.DropItem(itemIndex);
            RoomSystem.Room.rooms[currentRoomIndex].roomInventory.TryPickUp(itemIndex);
        }

        /// <summary>
        ///makes the player take damage
        /// </summary>
        public void TakeDamage(int damage)
        {
            playerLife-= damage;
            if(playerLife <= 0)
            {
                CheckHealth();
                playing = false;
            }
        }

        /// <summary>
        /// Outputs the player's health status
        /// </summary>
        public void CheckHealth()
        {
            if(playerLife < 0) { playerLife = 0; }
            Console.WriteLine();
            switch(playerLife)
            {
                case 3:
                    Console.WriteLine("You have 0/3 injuries, you feel fine.");
                    break;

                case 2:
                    Console.WriteLine("You have 1/3 injuries, you're struggling but still able to continue.");
                    break; 
                
                case 1:
                    Console.WriteLine("You have 2/3 injuries, you feel very hurt. You're on your last legs.");
                    break;

                case 0:
                    Console.WriteLine("You have 3/3 injuries. you are dead");
                    break;

                default:
                    Console.WriteLine($"you can take {playerLife} more injuries. You feel exceedingly well");
                    break;
            }
        }
    }
}
