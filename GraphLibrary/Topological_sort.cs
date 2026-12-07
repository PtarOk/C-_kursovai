using System;
using System.Collections.Generic;

namespace GraphLibrary
{ 
    public class Topological_sort : Graph_algorithm_base
    {
        public override string Name
        {
            get { return "Топологическая сортировка (алгоритм Кана)"; }
        }

        public override List<int> execute(Graph_base graph)
        {
            if (!(graph is Directed_graph))
                throw new Exception("Алгоритм работает только для ориентированных графов.");

            List<int> vertices = graph.get_vertices();
            List<Edge> edges = graph.get_edges();

            Dictionary<int, int> in_degree = new Dictionary<int, int>();// входящие степени
            foreach (int v in vertices)
                in_degree[v] = 0;

            foreach (Edge e in edges)
                in_degree[e.To]++;
             
            Queue<int> queue = new Queue<int>();// без входящих рёбер
            foreach (int v in vertices)
                if (in_degree[v] == 0)
                    queue.Enqueue(v);

            List<int> result = new List<int>();
            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                result.Add(u);

                foreach (Edge e in edges)
                {
                    if (e.From == u)
                    {
                        in_degree[e.To]--;
                        if (in_degree[e.To] == 0)
                            queue.Enqueue(e.To);
                    }
                }
            }

            if (result.Count != vertices.Count)
                throw new Exception("В графе есть цикл. Сортировка невозможна.");

            return result;
        }
    }
}