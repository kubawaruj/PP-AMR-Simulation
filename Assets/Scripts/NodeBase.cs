using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//[ExecuteAlways]
public abstract class NodeBase : MonoBehaviour, INode
{
    [SerializeField]
    public List<NodeBase> connectedNodes = new List<NodeBase>();
    public string Id { get; private set; }
    public abstract NodeType NodeType { get; }
    public GraphManager graphManager { get; private set; }

    public abstract void RegisterToCategoryNodes();
    void Awake()
    {
        Setup();
    }
    public void Setup()
    {
        SetGraphManager();
        ChangeNameInHierarchy();
        RegisterToAllNodes();
        RegisterToCategoryNodes();
        ConnectNeighbours();
    }

    public virtual void ConnectNeighbours()
    {
        //load and normal nodes mask on layer 6
        int normalLoadMask = 1 << 6;
        int sphereRadius = 10;
        Collider[] nodesInRange = Physics.OverlapSphere(transform.position, sphereRadius, normalLoadMask);
        //Debug.Log($"Found {nodesInRange.Count()} in {this.gameObject.name} sphere");
        foreach (Collider col in nodesInRange)
        {
            if (this.gameObject == col.gameObject)
            {
                continue;
            }
            var node = col.gameObject.GetComponent<NodeBase>();
            this.connectedNodes.Add(node);
        }
        
        //depo nodes mask on layer 7
        int depoMask = 1 << 7;
        sphereRadius = 5;
        
        Collider[] deposInRange = Physics.OverlapSphere(transform.position, sphereRadius, depoMask);
        //Debug.Log($"Found depos {deposInRange.Count()} in {this.gameObject.name} sphere");
        foreach (Collider col in deposInRange)
        {
            if (this.gameObject == col.gameObject)
            {
                continue;
            }
            var node = col.gameObject.GetComponent<NodeBase>();
            this.connectedNodes.Add(node);
            node.connectedNodes.Add(this);
        }

    }


    public void RegisterToAllNodes()
    {
        if(!graphManager.allNodes.Contains(this))
        {
            graphManager.allNodes.Add(this);
        }
    }
    //to można zmienić na coś bardziej static w sensie że jest jeden graphmanager na instancje to go odrazu przypisz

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


    void ChangeNameInHierarchy()
    {
        Vector3 pos = transform.position;
        Id = $"{pos.x:F2}_{pos.y:F2}_{pos.z:F2}";
        gameObject.name = $"{NodeType}_Node_[{Id}]";
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if(connectedNodes == null)
        {
            throw new MissingComponentException("ConnectedNodes");
        }

        foreach (var node in connectedNodes)
        {
            Gizmos.DrawLine(transform.position, node.transform.position);
        }
    }
}

