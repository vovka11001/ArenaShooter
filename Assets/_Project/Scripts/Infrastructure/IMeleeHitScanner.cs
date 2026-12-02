using System.Collections.Generic;

public interface IMeleeHitScanner 
{
    IReadOnlyList<HitReceiverView> Scan(float reach, float radius);
}