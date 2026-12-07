using System;

namespace ThreeKindoms.Data.Terrain
{
    /// <summary>地形類型「能不能」：可達、可建、可設陷阱、可築要塞、可燃、遮蔽視野。格子當下狀態見 LocationFlags。</summary>
    [Serializable]
    public struct TerrainFlags
    {
        public bool Reachable;
        public bool Construction;
        public bool Trap;
        public bool Fort;
        public bool Fireable;

        /// <summary>擋住穿過此格的直線視野；格內部隊只有相鄰的敵人看得到。</summary>
        public bool BlocksVision;
    }
}
