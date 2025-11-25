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


    void Start()
    {
        currentPath = null;
        SetGraphManager();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentPath == null)
            SetPath();
    }

    void SetPath()
    {   
        Debug.Log("Calling for a path");
        currentPath = graphManager.GetPath(transform);
        targetNode = currentPath[currentPath.Count() - 1];
        currentNodeIdx = 0;
        currentNode = currentPath[currentNodeIdx];
        
    }

    
    void SetGraphManager()
    {
        graphManager = GetComponentInParent<GraphManager>();
        if (graphManager == null)
        {
            graphManager = FindFirstObjectByType<GraphManager>();
        }
        if (graphManager == null)
        {
            throw new MissingComponentException("GraphManagerNotFound");
        }
    }

    //uznajmy ze mo¿e o jedno omin¹æ (np. wyprzedzanie)
    void OnTriggerEnter(Collider other)
    {
        NodeBase node = other.gameObject.GetComponent<NodeBase>();
        if (other.gameObject.GetComponent<NodeBase>() == currentNode)
        {
            UpdateCurrentNode(1);
        }
        else if (other.gameObject.GetComponent<NodeBase>() == currentPath[currentNodeIdx + 1])
        {
            UpdateCurrentNode(2);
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
            SetPath();
        }
    }

}
