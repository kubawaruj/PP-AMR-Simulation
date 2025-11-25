using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "EnvironmentConfig", menuName = "Configs/EnvironmentConfig", order = 1)]
public class EnvironmentConfig : ScriptableObject
{
    public int pathGenerationSeed = 0;

    [Header("Vehicle count")]
    public int vehicleCount = 1;
    
    [Header("Vehicle spawn seed -> position car spawns at")]
    public int carSpawnSeed = 0;

    [Header("Paths created for each car before instantiation")]
    public int pathBufferSize = 2;

    [Header("Max count of buffered paths")]
    public int pathListSize = 5;
}
