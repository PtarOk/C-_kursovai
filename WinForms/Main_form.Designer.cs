namespace GraphApp
{
    partial class Main_form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            lbl_edges = new Label();
            text_edges = new TextBox();
            btn_build = new Button();
            btn_sort = new Button();
            picture = new PictureBox();
            btn_save = new Button();
            btn_load = new Button();
            label_result = new Label();
            ((System.ComponentModel.ISupportInitialize)picture).BeginInit();
            SuspendLayout();

            // lbl_edges
            lbl_edges.AutoSize = true;
            lbl_edges.Location = new Point(10, 9);
            lbl_edges.Name = "lbl_edges";
            lbl_edges.Size = new Size(198, 20);
            lbl_edges.Text = "Рёбра (например: 1-2, 2-3):";

            // text_edges
            text_edges.Location = new Point(10, 32);
            text_edges.Name = "text_edges";
            text_edges.Size = new Size(400, 27);
            text_edges.Text = "1-2, 1-3, 2-4, 3-4, 4-5";
            label_result.AutoSize = true;

            // btn_build
            btn_build.Location = new Point(431, 32);
            btn_build.Name = "btn_build";
            btn_build.Size = new Size(100, 27);
            btn_build.Text = "Построить";
            btn_build.UseVisualStyleBackColor = true;
            btn_build.Click += btn_build_click;

            // btn_sort
            btn_sort.Location = new Point(537, 32);
            btn_sort.Name = "btn_sort";
            btn_sort.Size = new Size(107, 27);
            btn_sort.Text = "Сортировать";
            btn_sort.UseVisualStyleBackColor = true;
            btn_sort.Click += btn_sort_click;

            // picture
            picture.BackColor = Color.White;
            picture.BorderStyle = BorderStyle.FixedSingle;
            picture.Location = new Point(10, 70);
            picture.Name = "picture";
            picture.Size = new Size(634, 423);
            picture.TabStop = false;
            picture.Paint += picture_paint;

            // btn_save
            btn_save.Location = new Point(10, 499);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(120, 27);
            btn_save.Text = "Сохранить в файл";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_click;

            // btn_load
            btn_load.Location = new Point(136, 499);
            btn_load.Name = "btn_load";
            btn_load.Size = new Size(120, 27);
            btn_load.Text = "Загрузить из файла";
            btn_load.UseVisualStyleBackColor = true;
            btn_load.Click += btn_load_click;

            // label_result
            label_result.Font = new Font("Arial", 10F, FontStyle.Bold);
            label_result.Location = new Point(10, 534);
            label_result.Name = "label_result";
            label_result.Size = new Size(634, 30);
            label_result.Text = "Результат...";

            // Main_form
            ClientSize = new Size(672, 575);
            Controls.Add(label_result);
            Controls.Add(btn_load);
            Controls.Add(btn_save);
            Controls.Add(picture);
            Controls.Add(btn_sort);
            Controls.Add(btn_build);
            Controls.Add(text_edges);
            Controls.Add(lbl_edges);
            Name = "Main_form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Топологическая сортировка графа";
            ((System.ComponentModel.ISupportInitialize)picture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_edges;
        private System.Windows.Forms.TextBox text_edges;
        private System.Windows.Forms.Button btn_build;
        private System.Windows.Forms.Button btn_sort;
        private System.Windows.Forms.PictureBox picture;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_load;
        private System.Windows.Forms.Label label_result;
    }
}