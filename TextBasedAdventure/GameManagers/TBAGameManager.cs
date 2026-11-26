using System;
using System.Collections.Generic;
using System.Text;

namespace TextBasedAdventure.GameManagers
{
    internal class TBAGameManager
    {
        private static TBAGameManager? instance;

        public static TBAGameManager GetInstance()
        {
            if(instance == null)
            {
                instance = new TBAGameManager();
            }
            return instance;
        }

        public void Play()
        {

        }
    }
}
