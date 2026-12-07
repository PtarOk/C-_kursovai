using System.Collections.Generic;

namespace GraphLibrary
{ 
    public abstract class Graph_algorithm_base
    {
        public abstract string Name { get; }
         
        public abstract List<int> execute(Graph_base graph);
    }
}