using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace mono.Entities
{
    internal static class AStar
    {
        public static Queue<Node> ASTAR(Enemy enemy, Map Map)
        {
            Node Start = enemy.SurroundingNodes[0];
            Node Target = CM.Player.SurroundingNodes[0];

            PriorityQueue<Node, double> Border = new PriorityQueue<Node, double>();         //Priority queue dequeues lowest priority node in list
            Dictionary<Node, double> CostToNode = new Dictionary<Node, double>();           //Tracks the cost for each node from the start to it
            Dictionary<Node, Node> CameFromNode = new Dictionary<Node, Node>();             //Tracks then node which points to each node
            Border.Enqueue(Start, 0);
            CostToNode.Add(Start, 0);


            if (Target.TileType == TileType.wall)                                           //Prevents errors if player is clipped into wall
            {
                return null;
            }
            while (Border.Count > 0)                                                        //ensures all available nodes are checked
            {
                Node current = Border.Dequeue();

                if (current == Target)
                {
                    break;
                }

                foreach (Node n in current.Neigbour)
                {
                    if (n.TileType != TileType.wall)                                        //prevents route going through walls             
                    {
                        double cost = CostToNode[current] + 1;                              
                        if (!CostToNode.ContainsKey(n) || cost < CostToNode[n])             //adds the new cost if the cost is not present or the new cost is cheaper
                        {
                            CostToNode[n] = cost;
                            double priority = cost + Enemy.DistToNode(n, Target);
                            Border.Enqueue(n, priority);
                            CameFromNode[n] = current;
                        }
                    }
                }
            }
            if (CameFromNode.ContainsKey(Target))                                           //checks if player node has been found
            {
                Node currentRev = Target;                                                  
                Stack<Node> pathRev = new Stack<Node>();
                Queue<Node> path = new Queue<Node>();
                while (currentRev != Start)
                {
                    pathRev.Push(currentRev);                                               //pushes 
                    currentRev = CameFromNode[currentRev];
                }
                while (pathRev.Count > 0)
                {
                    path.Enqueue(pathRev.Pop());
                }

                return path;
            }

            return null;
        }

        
    }
}
