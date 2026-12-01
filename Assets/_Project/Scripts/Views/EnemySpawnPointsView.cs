using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawnPointsView : MonoBehaviour
{
   [SerializeField] private Transform[] _points;
   [SerializeField] private float _spreadRadius = 2f;

   public Vector3 GetRandomPosition()
   {
      Transform point = _points[Random.Range(0, _points.Length)];
      Vector2 offset = Random.insideUnitCircle * _spreadRadius;
      
      return point.position + new Vector3(offset.x, 0f, offset.y);
   }
}