using System;
using R3;

public class MeleeAttack : IDisposable
{
   private readonly Subject<Unit> _attackRequested =  new Subject<Unit>();

   public MeleeAttack(int damage, float range, float cooldownSeconds)
   {
      Damage = damage;
      Range = range;
      Performed = _attackRequested.ThrottleFirst(TimeSpan.FromSeconds(cooldownSeconds));
   }
   
   public int Damage { get; }
   public float Range { get; }
   public Observable<Unit> Performed { get; }

   public void TryAttack(float distanceToTarget)
   {
      if(distanceToTarget > Range)
         return;
      
      _attackRequested.OnNext(Unit.Default);
   }

   public void Dispose()
   {
      _attackRequested.Dispose();
   }
}