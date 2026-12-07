namespace GraphLibrary
{
    public class Undirected_graph : Graph_base
    {
        public override void add_edge(int from, int to)
        {
            add_vertex(from);
            add_vertex(to);
            edges.Add(new Edge(from, to));
            edges.Add(new Edge(to, from));
        }

        public override string get_graph_type()
        {
            return "Неориентированный граф";
        }
    }
}