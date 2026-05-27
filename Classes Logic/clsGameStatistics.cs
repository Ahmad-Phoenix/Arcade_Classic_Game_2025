using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Game_Arcade
{
    internal class clsGameStatistics
    {
        public int PlayerDeaths { get; set; }
        public long TotalHits { get; set; }
        public int ShipsDestroyed { get; set; }
        private float _HighestScore { get; set; }
        public float TotalScore { get; set; }
        public int BossShipsDestroyed { get; set; }

        public void FlushGameStatisticsCache()
        {
            PlayerDeaths = 0;
            TotalHits = 0;
            ShipsDestroyed = 0;
            _HighestScore = 0f;
            TotalScore = 0f;
    }

        public float HighestScores()
        {
            if (TotalScore >= _HighestScore)
            {
                _HighestScore = TotalScore;
                return _HighestScore;
            }
            else
            {
                return TotalScore;
            }
        }

        public bool Save()
        {
           return clsDataGameStatistics.UpdateDataGameStatistics(PlayerDeaths, TotalHits, ShipsDestroyed, _HighestScore, TotalScore, BossShipsDestroyed);
        }

    }

}
