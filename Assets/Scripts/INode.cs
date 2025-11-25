using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum NodeType
{
    Normal,
    Load,
    Depo
}
public interface INode
{
    public NodeType NodeType { get; }
    public void RegisterToAllNodes();
    public void RegisterToCategoryNodes();
    public void ConnectNeighbours();
}

