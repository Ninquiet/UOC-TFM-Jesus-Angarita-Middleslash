using System.Collections.Generic;

namespace Aberracion
{
    internal sealed class ArenaCollapseForecast
    {
        readonly Dictionary<ArenaTile,int> ranks = new Dictionary<ArenaTile,int>();
        bool dirty = true;
        int first = -1;
        public void Invalidate() => dirty = true;
        public float Remaining(ArenaTile tile,List<ArenaTile> order,int next,float timer,float interval)
        {
            if (!tile || !tile.IsSolid) return 0;
            if (tile.permanent) return float.PositiveInfinity;
            if (dirty || first != next)
            {
                ranks.Clear();
                int rank = 0;
                for(int i=next;i<order.Count;i++)
                    if(order[i] && order[i].IsSolid && !order[i].permanent) ranks[order[i]]=rank++;
                first=next;
                dirty=false;
            }
            return ranks.TryGetValue(tile,out int index)
                ? UnityEngine.Mathf.Max(0,interval-timer+index*interval) : float.PositiveInfinity;
        }
    }
}
