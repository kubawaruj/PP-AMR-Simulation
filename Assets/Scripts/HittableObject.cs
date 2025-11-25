using UnityEngine;

public class HittableObject : MonoBehaviour, IHittable
{
    [SerializeField]
    public HitData _hitData = new HitData
    {
        _points = 0, 
        _type = ObjectType.Unknown,
    };

    public HitData Hit() {  return _hitData; }
}
