namespace GraphLibrary
{
    
    public class Edge //ребра
    {
        private int from; // инкапсуляция
        private int to;

        public int From
        {
            get { return from; }
            set { from = value; }
        }

        public int To
        {
            get { return to; }
            set { to = value; }
        }

        public Edge(int from, int to)
        {
            this.from = from;
            this.to = to;
        }
    }
}