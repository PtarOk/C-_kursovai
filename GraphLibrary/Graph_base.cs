using System.Collections.Generic;

namespace GraphLibrary
{
    public abstract class Graph_base
    {
        protected List<int> vertices = new List<int>();
        protected List<Edge> edges = new List<Edge>();

        public void add_vertex(int id)
        {
            if (!vertices.Contains(id))
                vertices.Add(id);
        }

        public abstract void add_edge(int from, int to);

        public void add_edge(Edge e)
        {
            add_edge(e.From, e.To);
        }

        public virtual string get_graph_type()
        {
            return "Обычный граф";
        }

        public List<int> get_vertices() { return vertices; }
        public List<Edge> get_edges() { return edges; }
         
        public void clear()
        {
            vertices.Clear();
            edges.Clear();
        }
    }
}