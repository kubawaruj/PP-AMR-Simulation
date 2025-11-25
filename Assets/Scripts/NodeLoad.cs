using UnityEngine;

public class NodeLoad : NodeBase
{
    public override NodeType NodeType { get => NodeType.Load; }

    public override void RegisterToCategoryNodes()
    {
        if (!graphManager.loadNodes.Contains(this))
        {
            graphManager.loadNodes.Add(this);
        }
    }

    void Start()
    {

    }
}
