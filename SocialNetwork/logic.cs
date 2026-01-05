using System;
using System.Collections.Generic;
using System.Linq;

namespace SocialNetworkProject
{
    // modularize pathfinding strategies
    public interface IPathfindingStrategy<T> where T : notnull
    {
        Dictionary<T, double> GetShortestPaths(T startNode, Dictionary<T, List<Edge<T>>> adjacencyList);
    }

    // represent an edge in the graph
    public class Edge<T>
    {
        public T Target { get; set; }
        public double Weight { get; set; }
        public Edge(T target, double weight) { Target = target; Weight = weight; }
    }

    // bfs for unweighted networks
    public class BFSStrategy<T> : IPathfindingStrategy<T> where T : notnull
    {
        public Dictionary<T, double> GetShortestPaths(T startNode, Dictionary<T, List<Edge<T>>> adj)
        {
            var distances = adj.Keys.ToDictionary(node => node, node => double.PositiveInfinity);
            var queue = new Queue<T>();

            distances[startNode] = 0;
            queue.Enqueue(startNode);

            while (queue.Count > 0)
            {
                T current = queue.Dequeue();
                foreach (var edge in adj[current])
                {
                    if (distances[edge.Target] == double.PositiveInfinity)
                    {
                        distances[edge.Target] = distances[current] + 1;
                        queue.Enqueue(edge.Target);
                    }
                }
            }
            return distances;
        }
    }

    //Dijkstra for weighted networks
    public class DijkstraStrategy<T> : IPathfindingStrategy<T> where T : notnull
    {
        public Dictionary<T, double> GetShortestPaths(T startNode, Dictionary<T, List<Edge<T>>> adj)
        {
            var distances = adj.Keys.ToDictionary(node => node, node => double.PositiveInfinity);
            var pq = new PriorityQueue<T, double>();

            distances[startNode] = 0;
            pq.Enqueue(startNode, 0);

            while (pq.Count > 0)
            {
                T current = pq.Dequeue();
                foreach (var edge in adj[current])
                {
                    double newDist = distances[current] + edge.Weight;
                    if (newDist < distances[edge.Target])
                    {
                        distances[edge.Target] = newDist;
                        pq.Enqueue(edge.Target, newDist);
                    }
                }
            }
            return distances;
        }
    }

    //graph management
    public class Graph<T> where T : notnull
    {
        private Dictionary<T, List<Edge<T>>> adjacencyList = new Dictionary<T, List<Edge<T>>>();

        public void AddEdge(T source, T target, double weight = 1.0)
        {
            if (!adjacencyList.ContainsKey(source)) adjacencyList[source] = new List<Edge<T>>();
            if (!adjacencyList.ContainsKey(target)) adjacencyList[target] = new List<Edge<T>>();

            adjacencyList[source].Add(new Edge<T>(target, weight));
            adjacencyList[target].Add(new Edge<T>(source, weight)); // Social networks are typically undirected
        }

        public double CalculateInfluenceScore(T node, IPathfindingStrategy<T> strategy)
        {
            var distances = strategy.GetShortestPaths(node, adjacencyList);
            // Sum of shortest paths (Formula: n-1 / Sum(d(u,v)))
            double sumDistances = distances.Values.Where(d => d > 0 && d != double.PositiveInfinity).Sum();
            int n = adjacencyList.Count;

            return sumDistances == 0 ? 0 : (double)(n - 1) / sumDistances;
        }

        public List<T> GetAllNodes() => adjacencyList.Keys.ToList();
    }
}