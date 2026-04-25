using System;

namespace HGO
{
    [Serializable]
    public class EndGameQuestProgressData
    {
        public bool won;
        public int mapId;
        public int characterId;
        public int monstersKilled;
    }
}
