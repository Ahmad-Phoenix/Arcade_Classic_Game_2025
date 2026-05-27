using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Game_Arcade
{
    internal class clsGameLevels
    {

        public short TotalTargetsPerLevel { get; set; }
        public short CurrentTargets { get; set; }
        public short TotalGameLevels { get; set; }
        public bool HasAchievedLevelTargets()
        {
            return (CurrentTargets == TotalTargetsPerLevel);
        }

        public void Reset()
        {
            TotalTargetsPerLevel = TotalTargetsPerLevel;
            CurrentTargets = 0;
        }
    }
}
