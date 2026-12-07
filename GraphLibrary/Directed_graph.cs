namespace GraphLibrary
{
    public class Directed_graph : Graph_base
    {
        public override void add_edge(int from, int to)
        {
            add_vertex(from);
            add_vertex(to);
            edges.Add(new Edge(from, to));
        }

        public override string get_graph_type()
        {
            return "Ориентированный граф";
        }
    }
}