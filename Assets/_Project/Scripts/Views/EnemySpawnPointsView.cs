using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawnPointsView : MonoBehaviour
{
   [SerializeField] private Transform[] _points;

   public IReadOnlyList<Vector3> GetPositions()
   {
      return _points.Select(point => point.position).ToArray();
   }
}