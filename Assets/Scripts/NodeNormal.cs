using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class NodeNormal : NodeBase
{
    public override NodeType NodeType { get => NodeType.Normal; }

    public override void RegisterToCategoryNodes()
    {
        if (!graphManager.normalNodes.Contains(this))
        {
            graphManager.normalNodes.Add(this);
        }
    }

    void Start()
    {
       
    }
}
