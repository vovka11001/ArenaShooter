using System;
using R3;

public class MeleeAttack : IDisposable
{
   private readonly Subject<Unit> _attackRequested =  new Subject<Unit>();
   private readonly float _sqrRange;

   public MeleeAttack(int damage, float range, float cooldownSeconds)
   {
      Damage = damage;
      Range = range;
      _sqrRange = range * range;
      Performed = _attackRequested.ThrottleFirst(TimeSpan.FromSeconds(cooldownSeconds));
   }

   public int Damage { get; }
   public float Range { get; }
   public Observable<Unit> Performed { get; }

   public void TryAttack(float sqrDistanceToTarget)
   {
      if(IsInRange(sqrDistanceToTarget) == false)
         return;

      _attackRequested.OnNext(Unit.Default);
   }

   public bool IsInRange(float sqrDistanceToTarget)
   {
      return sqrDistanceToTarget <= _sqrRange;
   }

   public void Dispose()
   {
      _attackRequested.Dispose();
   }
}