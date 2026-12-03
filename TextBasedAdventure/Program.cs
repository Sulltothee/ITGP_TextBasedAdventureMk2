using TextBasedAdventure.GameManagers;

namespace TextBasedAdventure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Allowing the user to play their choice of the inventory manager or text adventure
            Console.WriteLine("Input 1 to play the inventory manager, Input 2 to play the text based adventure");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int intInput) && intInput < 3 && intInput > 0)
                {
                    Console.Clear();
                    if (intInput == 1) { InventoryGameManager.GetInstance().Play(); return; }

                    TBAGameManager.GetInstance().Play();
                }
            }
        }
    }
}
