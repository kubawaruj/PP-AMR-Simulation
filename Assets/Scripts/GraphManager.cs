using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Random = System.Random;

public class GraphManager : MonoBehaviour
{
    [SerializeField]
    public EnvironmentConfig config;
    //dodaj system eventów do ³apania czy trasy zbufferowana do CarSpawnera.
    [SerializeField]
    public List<NodeBase> allNodes = new List<NodeBase>();
    [SerializeField]
    public List<NodeDepo> depoNodes = new List<NodeDepo>();
    [SerializeField]
    public List<NodeLoad> loadNodes = new List<NodeLoad>();
    [SerializeField]
    public List<NodeNormal> normalNodes = new List<NodeNormal>();



    //S³ownik zawiera pocz¹tki trasy i ca³¹ trasê, wiêc jak bêdzie siê szuka³o noda dla najbli¿szego auta to
    //Mo¿na st¹d kluczami i jest fast as fuckkkkk i wtedy nie muszê siê baæ o ten index amru?
    //NodeBase - pocz¹tek, Queue - kolejka ¿eby te trasy znika³y same, NodeBase[] - trasa
    public Dictionary<NodeBase, Queue<NodeBase[]>> bufferedPaths = new();
    public Dictionary<NodeBase, int> nodeToIndex = new Dictionary<NodeBase, int>();

    public static Random rnd;

    private bool bufferingFinished = false;



    void Awake()
    {
        Setup();
    }

    void Start()
    {
        PreBufferPaths();
    }

    void Update()
    {

    }

    public void Setup()
    {
        rnd = new Random(config.pathGenerationSeed);
        foreach (var loadNode in loadNodes)
        {
            bufferedPaths[loadNode] = new Queue<NodeBase[]>();
        }
        for (int i = 0; i < allNodes.Count; i++)
        {
            nodeToIndex[allNodes[i]] = i;
        }
    }

    public void PreBufferPaths()
    {
        foreach (var loadNode in loadNodes)
        {
            for (int i = 0; i < 2; i++)
            {
                NodeBase startNode = loadNode;
                NodeBase endNode = depoNodes[rnd.Next(0, depoNodes.Count)];
                var path = A_star(startNode, endNode);
                bufferedPaths[startNode].Enqueue(path);
                PrintPath(path);
            }
        }
        
    }
    public IEnumerator BufferPathsCoroutine()
    {
        while (true)
        {
            foreach (var loadNode in loadNodes)
            {
                var queue = bufferedPaths[loadNode];
                while(queue.Count() < config.pathBufferSize)
                {
                    NodeBase startNode = loadNode;
                    NodeBase endNode = depoNodes[rnd.Next(0, depoNodes.Count)];
                    var path = A_star(startNode, endNode);
                    PrintPath(path);
                }
            }
        }
    }
    
    public NodeBase[] A_star(NodeBase startNode, NodeBase endNode)
    {
        HashSet<NodeBase> openSet = new HashSet<NodeBase>() {startNode};
        Dictionary<NodeBase, NodeBase> cameFrom = new Dictionary<NodeBase, NodeBase>();

        Dictionary <NodeBase, float> gScores = new Dictionary<NodeBase, float>(); 
        foreach(var node in allNodes)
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

        while(openSet.Count != 0)
        {
            var current = openSet.OrderBy(n => fScores[n]).First();
            if (current == endNode)
            {
                return ReconstructPath(cameFrom, current);            
            }
            openSet.Remove(current);
            foreach(var neighbour in current.connectedNodes)
            {
                var tentative_gScore = gScores[current] + Heuristic(current, neighbour);
                if(tentative_gScore < gScores[neighbour])
                {
                    cameFrom[neighbour] = current;
                    gScores[neighbour] = tentative_gScore;
                    fScores[neighbour] = tentative_gScore + Heuristic(neighbour, endNode);
                    if(!openSet.Contains(neighbour))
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
        while(cameFrom.ContainsKey(current))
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
}
