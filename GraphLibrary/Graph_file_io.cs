using System;
using System.Collections.Generic;
using System.IO;

namespace GraphLibrary
{
    public static class Graph_file_io
    {
        public static void save(Graph_base graph, string path)
        {
            List<string> lines = new List<string>();
            lines.Add(graph is Directed_graph ? "DIRECTED" : "UNDIRECTED");
            lines.Add("# рёбра в формате from-to");

            foreach (Edge e in graph.get_edges())
            {
                // только однf копия (from <= to).
                if (graph is Undirected_graph && e.From > e.To)
                    continue;

                lines.Add(e.From + "-" + e.To);
            }

            File.WriteAllLines(path, lines);
        }

        public static Graph_base load(string path)
        {
            string[] lines = File.ReadAllLines(path);
            Graph_base graph = null;

            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line == "" || line.StartsWith("#")) continue;
                 
                if (graph == null)
                {
                    if (line.Equals("DIRECTED"))
                        graph = new Directed_graph();
                    else if (line.Equals("UNDIRECTED"))
                        graph = new Undirected_graph();
                    else
                        throw new Exception(
                            "Первая строка должна указывать тип графа: DIRECTED или UNDIRECTED.");
                    continue;
                }

                string[] parts = line.Split('-');
                if (parts.Length != 2)
                    throw new Exception("Неверный формат ребра: '" + line + "'");

                int from, to;
                if (!int.TryParse(parts[0], out from) || !int.TryParse(parts[1], out to))
                    throw new Exception("Ошибка в ребре: '" + line + "'. Вершины должны быть целыми.");

                if (from == to)
                    throw new Exception("Петли не поддерживаются: '" + line + "'");

                graph.add_edge(from, to);
            }

            if (graph == null)
                throw new Exception("Файл пуст или не содержит типа графа.");

            return graph;
        }
    }
}