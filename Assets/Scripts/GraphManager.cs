using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

public class GraphManager : MonoBehaviour
{
    [SerializeField]
    public EnvironmentConfig config;
    //dodaj system event�w do �apania czy trasy zbufferowana do CarSpawnera.
    [SerializeField]
    public List<NodeBase> allNodes = new List<NodeBase>();
    [SerializeField]
    public List<NodeDepo> depoNodes = new List<NodeDepo>();
    [SerializeField]
    public List<NodeLoad> loadNodes = new List<NodeLoad>();
    [SerializeField]
    public List<NodeNormal> normalNodes = new List<NodeNormal>();



    //S�ownik zawiera pocz�tki trasy i ca�� tras�, wi�c jak b�dzie si� szuka�o noda dla najbli�szego auta to
    //Mo�na st�d kluczami i jest fast as fuckkkkk i wtedy nie musz� si� ba� o ten index amru?
    //NodeBase - pocz�tek, Queue - kolejka �eby te trasy znika�y same, NodeBase[] - trasa
    public Dictionary<NodeBase, Queue<NodeBase[]>> bufferedPaths = new();

    public static Random rnd;

    public bool bufferingFinished = false;

    void Start()
    {
        Setup();
        PreBufferPaths();
        StartCoroutine(BufferPathsCoroutine());
    }

    public void Setup()
    {
        rnd = new Random(config.pathGenerationSeed);
        foreach (var loadNode in loadNodes)
        {
            bufferedPaths[loadNode] = new Queue<NodeBase[]>();
        }
        Debug.Log($"Queue size = {bufferedPaths.Count}");
    }

    public void PreBufferPaths()
    {
        foreach (var loadNode in loadNodes)
        {
            for (int i = 0; i < config.pathPreBufferSize; i++)
            {
                NodeBase startNode = loadNode;
                NodeBase endNode = depoNodes[rnd.Next(0, depoNodes.Count)];
                var path = A_star(startNode, endNode);
                bufferedPaths[startNode].Enqueue(path);
                PrintPath(path);
            }
        }
        
        bufferingFinished = true;
        Debug.Log($" Buffering over - switching to {bufferingFinished}");

    }
    public IEnumerator BufferPathsCoroutine()
    {
        Debug.Log("Started couroutine");
        while (true)
        {
            foreach (var loadNode in loadNodes)
            {
                var queue = bufferedPaths[loadNode];
                while (queue.Count() < config.pathBufferSize)
                {
                    NodeBase startNode = loadNode;
                    NodeBase endNode = depoNodes[rnd.Next(0, depoNodes.Count)];
                    var path = A_star(startNode, endNode);
                    bufferedPaths[startNode].Enqueue(path);
                    yield return null;
                }
            }
            yield return null;
        }
    }

    public NodeBase[] A_star(NodeBase startNode, NodeBase endNode)
    {
        HashSet<NodeBase> openSet = new HashSet<NodeBase>() { startNode };
        Dictionary<NodeBase, NodeBase> cameFrom = new Dictionary<NodeBase, NodeBase>();

        Dictionary<NodeBase, float> gScores = new Dictionary<NodeBase, float>();
        foreach (var node in allNodes)
        {
            gScores[node] = float.MaxValue;
        }
        gScores[startNode] = 0;

        Dictionary<NodeBase, float> fScores = new Dictionary<NodeBase, float>();
        foreach (var node in allNodes)
        {
            fScores[node] = float.MaxValue;
        }
        fScores[startNode] = Heuristic(startNode, endNode);

        while (openSet.Count != 0)
        {
            var current = openSet.OrderBy(n => fScores[n]).First();
            if (current == endNode)
            {
                return ReconstructPath(cameFrom, current);
            }
            openSet.Remove(current);
            foreach (var neighbour in current.connectedNodes)
            {
                var tentative_gScore = gScores[current] + Heuristic(current, neighbour);
                if (tentative_gScore < gScores[neighbour])
                {
                    cameFrom[neighbour] = current;
                    gScores[neighbour] = tentative_gScore;
                    fScores[neighbour] = tentative_gScore + Heuristic(neighbour, endNode);
                    if (!openSet.Contains(neighbour))
                    {
                        openSet.Add(neighbour);
                    }
                }
            }

        }
        return null;
    }
    public NodeBase[] ReconstructPath(Dictionary<NodeBase, NodeBase> cameFrom, NodeBase node)
    {
        List<NodeBase> path = new List<NodeBase> { node };
        var current = node;
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(current);
        }
        path.Reverse();
        return path.ToArray();

    }
    public void PrintPath(NodeBase[] path)
    {
        if (path == null || path.Length == 0)
        {
            Debug.Log("Path is empty or null.");
            return;
        }

        string result = "PATH:\n";

        for (int i = 0; i < path.Length; i++)
        {
            result += $"{i}. {path[i].name}\n";
        }

        Debug.Log(result);
    }
    public float Heuristic(NodeBase node, NodeBase endNode)
    {
        return Vector3.Distance(node.transform.position, endNode.transform.position);
    }
    public NodeBase[] GetPath(Transform vehicle)
    {
        float distance = float.MaxValue;
        NodeBase startNode = null;
        foreach (var node in loadNodes)
        {
            var dist = Vector3.Distance(vehicle.position, node.transform.position);
            if (dist < distance)
            {
                distance = dist;
                startNode = node;
            }
        }
        return bufferedPaths[startNode].Dequeue();
    }
    public NodeBase[] GetRandomPath()
    {
        return bufferedPaths[loadNodes[rnd.Next(0, loadNodes.Count)]].Dequeue();
    }
}
