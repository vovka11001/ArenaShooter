using UnityEngine;

public static class AnimationHashes
{
    public static class Parameters
    {
        public static readonly int MoveX = Animator.StringToHash("MoveX");
        public static readonly int MoveY = Animator.StringToHash("MoveY");
        public static readonly int IsMelee = Animator.StringToHash("IsMelee");
        public static readonly int IsDead = Animator.StringToHash("IsDead");
        public static readonly int Shoot = Animator.StringToHash("Shoot");
        public static readonly int Slash = Animator.StringToHash("Slash");
        public static readonly int Hit = Animator.StringToHash("Hit");
    }

    public static class States
    {
        public static readonly int Empty = Animator.StringToHash("Empty");
        public static readonly int Death = Animator.StringToHash("Death");
        public static readonly int Shoot = Animator.StringToHash("Shoot");
        public static readonly int Slash = Animator.StringToHash("Slash");
    }
}
