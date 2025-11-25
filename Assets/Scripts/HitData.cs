using System;

[Serializable]
public struct HitData
{
    public int _points;
    public ObjectType _type;

    public HitData(int points, ObjectType type)
    {
        _points = points;
        _type = type;
    }
}

