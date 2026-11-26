using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure
{
    internal class GameManager
    {
        private static GameManager instance;

        public GameManager GetInstance()
        {
            if(instance == null)
            {
                instance = new GameManager();
            }
            return instance;
        }
    }
}
