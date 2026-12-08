using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class EnemyActivities
    {
        readonly List<IEnemyActivity> activities = new List<IEnemyActivity>();

        public EnemyActivities(GameObject actor)
        {
            foreach (var component in actor.GetComponents<MonoBehaviour>())
                if (component is IEnemyActivity activity) activities.Add(activity);
        }

        public bool IsAirborne
        {
            get
            {
                foreach (var activity in activities)
                    if (activity.IsAirborne) return true;
                return false;
            }
        }

        public void SetEnabled(bool enabled)
        {
            foreach (var activity in activities) activity.SetSimulationEnabled(enabled);
        }
    }
}
