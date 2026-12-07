using GraphLibrary;

namespace GraphApp
{
    public partial class Main_form : Form
    {
        private Graph_base graph;        
        private Graph_drawer_base drawer;       // отрисовка
        private Graph_algorithm_base algorithm;    // алгоритм

        public Main_form()
        {
            InitializeComponent();
            algorithm = new Topological_sort();
            label_result.Text = "Алгоритм: " + algorithm.Name;
        }

        private void btn_build_click(object sender, EventArgs e)
        {
            try
            {
                Graph_base new_graph = new Directed_graph();
                string input = text_edges.Text;
                string[] parts = input.Split(',');

                bool has_errors = false;

                foreach (string part in parts)
                {
                    string p = part.Trim();
                    if (p == "") continue;

                    string[] nums = p.Split('-');
                    if (nums.Length != 2)
                    {
                        MessageBox.Show("Неверный формат ребра: '" + p +
                            "'. Используйте дефис (например: 1-2).");
                        has_errors = true;
                        break;
                    }

                    int from, to;
                    if (!int.TryParse(nums[0], out from) ||
                        !int.TryParse(nums[1], out to))
                    {
                        MessageBox.Show("Ошибка в ребре: '" + p +
                            "'. Вершины должны быть целыми числами.");
                        has_errors = true;
                        break;
                    }

                    if (from == to)
                    {
                        MessageBox.Show("Ошибка в ребре: '" + p +
                            "'. Петли недопустимы для топологической сортировки.");
                        has_errors = true;
                        break;
                    }

                    new_graph.add_edge(from, to);
                }

                if (has_errors) return;

                graph = new_graph;
                drawer = new Simple_graph_drawer(graph);
                picture.Invalidate();

                label_result.Text = graph.get_graph_type() +
                    ". Вершин: " + graph.get_vertices().Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Непредвиденная ошибка: " + ex.Message);
            }
        }

        private void btn_sort_click(object sender, EventArgs e)
        {
            if (graph == null || graph.get_vertices().Count == 0)
            {
                MessageBox.Show("Сначала постройте граф.");
                return;
            }

            try
            {
                List<int> order = algorithm.execute(graph);
                label_result.Text = "Порядок: " + string.Join(" -> ", order);
            }
            catch (Exception ex)
            {
                label_result.Text = "Ошибка: " + ex.Message;
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picture_paint(object sender, PaintEventArgs e)
        {
            if (drawer != null) drawer.draw(e.Graphics);
            else e.Graphics.Clear(Color.White);
        }

        private void btn_save_click(object sender, EventArgs e)
        {
            if (graph == null || graph.get_vertices().Count == 0)
            {
                MessageBox.Show("Нечего сохранять: граф пуст.");
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстовые файлы (*.dat)|*.dat|Все файлы (*.*)|*.*";
                dlg.FileName = "graph.dat";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(dlg.FileName, text_edges.Text);
                    label_result.Text = "Граф сохранён в " + dlg.FileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_load_click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Текстовые файлы (*.dat)|*.dat|Все файлы (*.*)|*.*";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string content = File.ReadAllText(dlg.FileName).Trim();
                    if (content.Length == 0)
                    {
                        MessageBox.Show("Файл пуст.");
                        return;
                    }

                    text_edges.Text = content;

                    btn_build_click(sender, e);

                    if (graph != null && graph.get_vertices().Count > 0)
                        label_result.Text = "Загружен из " + dlg.FileName + ". " + label_result.Text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}