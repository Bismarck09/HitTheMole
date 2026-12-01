using UnityEngine;

public struct HoleAndMoleLoadProgress
{
    public readonly int Created;
    public readonly int Total;

    public HoleAndMoleLoadProgress(int created, int total)
    {
        Created = created;
        Total = total;
    }

    public float Percent => Total > 0 ? (float)Created / Total * 100 : 0;
}
