using System.Collections.Generic;
using UnityEngine;

public class BehaviourTree
{
    Behaviour Bt = new Behaviour();
    class Node: Blackboard
    {
        public List<Node> Child;
        

        public Node()
        {

        }
    }
    protected class NodeManager
    {

        public NodeManager()
        {

        }
    }
    private class data
    {

    }
}

