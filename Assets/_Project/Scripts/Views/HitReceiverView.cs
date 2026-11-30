using R3;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class HitReceiverView : MonoBehaviour
{
   private readonly Subject<int> _hitReceived = new Subject<int>();
   
   public Observable<int> HitReceived => _hitReceived;

   public void ReceiveHit(int damage)
   {
       _hitReceived.OnNext(damage);
   }

   private void OnDestroy()
   {
       _hitReceived.Dispose();
   }
}