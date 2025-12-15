using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;

public class RecCenterGraph
{
    private Dictionary<RecreationalCenter, List<Edge>> adjList;
    private DatabaseManager dbManager;

    public RecCenterGraph(DatabaseManager db)
    {
        adjList = new Dictionary<RecreationalCenter, List<Edge>>();
        dbManager = db;
        LoadFromDatabase();
    }

    private void LoadFromDatabase()
    {
        var centers = dbManager.LoadAllCenters();

        foreach (var center in centers)
        {
            adjList[center] = new List<Edge>();
        }

        var connections = dbManager.LoadAllConnections();
        foreach (var (fromId, toId, distance) in connections)
        {
            var from = centers.FirstOrDefault(c => c.Id == fromId);
            var to = centers.FirstOrDefault(c => c.Id == toId);

            if (from != null && to != null)
            {
                adjList[from].Add(new Edge(from, to, distance));
                adjList[to].Add(new Edge(to, from, distance));
            }
        }
    }

    public void AddCenter(RecreationalCenter center)
    {
        if (!adjList.ContainsKey(center))
        {
            center.Id = dbManager.AddCenter(center);
            adjList[center] = new List<Edge>();
        }
    }

    public void AddSportToCenter(RecreationalCenter center, Sport sport)
    {
        if (!center.Sports.Any(s => s.Name == sport.Name))
        {
            center.Sports.Add(sport);
            dbManager.AddSport(center.Id, sport);
        }
    }

    public void AddEdge(RecreationalCenter from, RecreationalCenter to, double distance)
    {
        if (!adjList.ContainsKey(from) || !adjList.ContainsKey(to)) return;
        if (adjList[from].Any(e => e.To == to)) return;

        adjList[from].Add(new Edge(from, to, distance));
        adjList[to].Add(new Edge(to, from, distance));
        dbManager.AddConnection(from.Id, to.Id, distance);
    }

    public List<RecreationalCenter> GetAllCenters()
    {
        return adjList.Keys.ToList();
    }

    public List<Edge> GetConnections(RecreationalCenter center)
    {
        return adjList.ContainsKey(center) ? adjList[center] : new List<Edge>();
    }

    // Dijkstra's Shortest Path Algorithm
    public Dictionary<RecreationalCenter, double> FindShortestPaths(RecreationalCenter start)
    {
        var distances = new Dictionary<RecreationalCenter, double>();
        var visited = new HashSet<RecreationalCenter>();
        var pq = new SortedSet<(double dist, RecreationalCenter center)>(
            Comparer<(double, RecreationalCenter)>.Create((a, b) =>
            {
                int cmp = a.Item1.CompareTo(b.Item1);
                return cmp != 0 ? cmp : a.Item2.GetHashCode().CompareTo(b.Item2.GetHashCode());
            }));

        foreach (var center in adjList.Keys)
        {
            distances[center] = double.MaxValue;
        }
        distances[start] = 0;
        pq.Add((0, start));

        while (pq.Count > 0)
        {
            var current = pq.Min;
            pq.Remove(current);

            if (visited.Contains(current.center)) continue;
            visited.Add(current.center);

            foreach (var edge in adjList[current.center])
            {
                double newDist = distances[current.center] + edge.Distance;
                if (newDist < distances[edge.To])
                {
                    distances[edge.To] = newDist;
                    pq.Add((newDist, edge.To));
                }
            }
        }

        return distances;
    }
}