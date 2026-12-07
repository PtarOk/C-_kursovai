using System;
using System.Collections.Generic;
using System.Drawing;

namespace GraphLibrary
{
    public class Simple_graph_drawer : Graph_drawer_base
    {
        private Dictionary<int, PointF> points = new Dictionary<int, PointF>();

        public Simple_graph_drawer(Graph_base g) : base(g)
        {
            place_vertices();
        }

        private void place_vertices()
        {
            List<int> vertices = graph.get_vertices();
            int n = vertices.Count;
            if (n == 0) return;

            float cx = 317;  // центр picture (634/2)
            float cy = 211;  // центр picture (423/2)
            float r = 160;

            for (int i = 0; i < n; i++)
            {
                double angle = 2 * Math.PI * i / n;
                float x = cx + (float)(r * Math.Cos(angle));
                float y = cy + (float)(r * Math.Sin(angle));
                points[vertices[i]] = new PointF(x, y);
            }
        }

        public override void draw(Graphics g)
        {
            g.Clear(Color.White);

            Font font = new Font("Arial", 11, FontStyle.Bold);
            Pen edge_pen = new Pen(Color.Black, 2);
            Pen border_pen = new Pen(Color.Black, 2);
            Brush fill_brush = Brushes.LightBlue;
            float radius = 20;

            bool directed = graph is Directed_graph;

            // 1Рёбра
            foreach (Edge e in graph.get_edges())
            {
                // у неориентированного графа каждое ребро хранится дважды
                if (!directed && e.From > e.To) continue;

                PointF p1 = points[e.From];
                PointF p2 = points[e.To];

                float dx = p2.X - p1.X;
                float dy = p2.Y - p1.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len == 0) continue;

                PointF start = new PointF(p1.X + dx * radius / len, p1.Y + dy * radius / len);
                PointF end = new PointF(p2.X - dx * radius / len, p2.Y - dy * radius / len);

                g.DrawLine(edge_pen, start, end);

                if (directed)
                {
                    double angle = Math.Atan2(dy, dx);
                    float arrowLen = 12;
                    float a1 = (float)(angle - 2.6);
                    float a2 = (float)(angle + 2.6);

                    PointF arrow1 = new PointF(
                        end.X + arrowLen * (float)Math.Cos(a1),
                        end.Y + arrowLen * (float)Math.Sin(a1));
                    PointF arrow2 = new PointF(
                        end.X + arrowLen * (float)Math.Cos(a2),
                        end.Y + arrowLen * (float)Math.Sin(a2));

                    g.DrawLine(edge_pen, end, arrow1);
                    g.DrawLine(edge_pen, end, arrow2);
                }
            }

            // Вершины
            foreach (int v in graph.get_vertices())
            {
                PointF p = points[v];
                RectangleF rect = new RectangleF(p.X - radius, p.Y - radius,
                                                 radius * 2, radius * 2);
                g.FillEllipse(fill_brush, rect);
                g.DrawEllipse(border_pen, rect);

                string text = v.ToString();
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, Brushes.Black,
                    p.X - size.Width / 2, p.Y - size.Height / 2);
            }
        }
    }
}