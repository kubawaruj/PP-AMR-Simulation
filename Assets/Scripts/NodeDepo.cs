using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NodeDepo: NodeBase
{
    public override NodeType NodeType { get => NodeType.Depo; }

    public uint neighbourRadius = 9;

    public override void ConnectNeighbours()
    {
        NodeDepo[] depoNodes = transform.parent.GetComponentsInChildren<NodeDepo>();
        foreach(var depo in depoNodes)
        {
            if (depo == this)
            {
                continue;
            }
            if (Vector3.Distance(this.transform.position, depo.transform.position) < neighbourRadius)
            {
                connectedNodes.Add(depo);
            }
        }
        //dodaj collider (walnij triggera i w sumie siê to mo¿e przydaæ to pathfindingu
        //bo jak wjedzie w collider to wtedy mo¿esz mu aktualizowaæ co dalej)
        //do normalnodów i u¿yj bardzo ma³ego dystansu
    }
    

    public override void RegisterToCategoryNodes()
    {
        if (!graphManager.depoNodes.Contains(this))
        {
            graphManager.depoNodes.Add(this);
        }    
    }

    void Start()
    {

    }
}
