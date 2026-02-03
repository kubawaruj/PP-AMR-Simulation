using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;

public class VehiclePathfinder : MonoBehaviour
{
    [SerializeField]
    public VehicleController controller;
    [SerializeField]
    public NodeBase[] currentPath;
    [SerializeField]
    public NodeBase currentNode;
    [SerializeField]
    public int currentNodeIdx;
    [SerializeField]
    public NodeBase targetNode;

    GraphManager graphManager;

    public event Action<int> OnNodeReachedEvent; //int - how many nodes travelled through
    public event Action OnPathCompletedEvent;
    public event Action OnPathReady; //flips a bool in an agent


    void Start()
    {
        SetGraphManager();
    }

    void Update()
    {
        if (graphManager.bufferingFinished && currentPath.Length == 0)
        {
            SetPath();
            OnPathReady?.Invoke();
        }
    }

    void SetPath()
    {
        Debug.Log("Calling for a path");
        currentPath = graphManager.GetPath(transform);
        targetNode = currentPath.Last();
        currentNodeIdx = 0;
        currentNode = currentPath[currentNodeIdx];

    }
    public void SetRandomPath()
    {
        Debug.Log("Calling for a random path");
        currentPath = graphManager.GetRandomPath();
        targetNode = currentPath.Last();
        currentNodeIdx = 0;
        currentNode = currentPath[currentNodeIdx];
    }


    void SetGraphManager()
    {
        graphManager = transform.root.GetComponentInChildren<GraphManager>();
    }

    //uznajmy ze mo�e o jedno omin�� (np. wyprzedzanie)
    void OnTriggerEnter(Collider other)
    {
        OnNodeTrigger(other);
    }


    void OnNodeTrigger(Collider other)
    {
        NodeBase node = other.gameObject.GetComponent<NodeBase>();
        if (other.gameObject.GetComponent<NodeBase>() == currentNode)
        {
            UpdateCurrentNode(1);
            OnNodeReachedEvent?.Invoke(1);

        }
        else if (currentNodeIdx + 1 < currentPath.Length && 
            other.gameObject.GetComponent<NodeBase>() == currentPath[currentNodeIdx + 1])
        {
            UpdateCurrentNode(2);
            OnNodeReachedEvent?.Invoke(2);
        }
    }

    void UpdateCurrentNode(int travelledNodeCount)
    {
        currentNodeIdx = currentNodeIdx + travelledNodeCount;
        if (currentNodeIdx != currentPath.Count())
        {
            currentNode = currentPath[currentNodeIdx];
        }
        else
        {
            OnPathCompletedEvent?.Invoke();
            SetPath();
        }
    }

    public void ResetPath()
    {
        if (!graphManager.bufferingFinished)
        {
            return;
        }
        if (currentPath.Length == 0)
        {
            SetPath();
        }
        currentNode = currentPath[0];
        targetNode = currentPath.Last();
        currentNodeIdx = 0;
    }

    public float CalculateMaxPathDistance()
    {
        float distance = 0;
        for (int i = 0; i < currentPath.Length - 1; i++)
        {
            distance += Vector3.Distance(currentPath[i].transform.position,
                currentPath[i + 1].transform.position);
        }
        return distance;
    }

    //terrible hack when vehicle respawns within trigger collider
    public void ForceNodeReached()
    {
        UpdateCurrentNode(1);
        OnNodeReachedEvent?.Invoke(1);
    }

}
