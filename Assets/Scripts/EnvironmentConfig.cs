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

    [Header("Paths created for each load node before instantiation")]
    public int pathPreBufferSize = 2;
    [Header("Paths created for each load node after instantiation")]
    public int pathBufferSize = 10;
}
