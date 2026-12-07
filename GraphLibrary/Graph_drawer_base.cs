using System.Drawing;

namespace GraphLibrary
{
    public abstract class Graph_drawer_base
    {
        protected Graph_base graph;
        public Graph_drawer_base(Graph_base g) { graph = g; }
        public abstract void draw(Graphics g);
    }
}