#nullable disable
namespace FitnessTracker.Forms
{
    partial class ProgressForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Layout of this form. Edit it visually in Visual Studio (Design view).</summary>
        private void InitializeComponent()
        {
            tabsProgress = new TabControl();
            tabExercise = new TabPage();
            pnlExerciseChart = new Panel();
            pnlExerciseBar = new FlowLayoutPanel();
            lblExercise = new Label();
            cmbExercise = new ComboBox();
            lblShow = new Label();
            cmbMetric = new ComboBox();
            lblPr = new Label();
            tabBody = new TabPage();
            pnlBodyChart = new Panel();
            listMetrics = new ListBox();
            pnlBodyBar = new FlowLayoutPanel();
            lblMetricDate = new Label();
            dtpMetricDate = new DateTimePicker();
            lblMetricWeight = new Label();
            nudMetricWeight = new NumericUpDown();
            btnAddMetric = new Button();
            btnDeleteMetric = new Button();
            lblTitle = new Label();
            tabsProgress.SuspendLayout();
            tabExercise.SuspendLayout();
            pnlExerciseBar.SuspendLayout();
            tabBody.SuspendLayout();
            pnlBodyBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMetricWeight).BeginInit();
            SuspendLayout();
            // 
            // tabsProgress
            // 
            tabsProgress.Controls.Add(tabExercise);
            tabsProgress.Controls.Add(tabBody);
            tabsProgress.Dock = DockStyle.Fill;
            tabsProgress.Font = new Font("Segoe UI", 10F);
            tabsProgress.Location = new Point(20, 82);
            tabsProgress.Name = "tabsProgress";
            tabsProgress.SelectedIndex = 0;
            tabsProgress.Size = new Size(960, 498);
            tabsProgress.TabIndex = 0;
            // 
            // tabExercise
            // 
            tabExercise.BackColor = Color.FromArgb(241, 245, 249);
            tabExercise.Controls.Add(pnlExerciseChart);
            tabExercise.Controls.Add(pnlExerciseBar);
            tabExercise.Location = new Point(4, 37);
            tabExercise.Name = "tabExercise";
            tabExercise.Padding = new Padding(10);
            tabExercise.Size = new Size(952, 457);
            tabExercise.TabIndex = 1;
            tabExercise.Text = "Exercise progress";
            // 
            // pnlExerciseChart
            // 
            pnlExerciseChart.BackColor = Color.White;
            pnlExerciseChart.Dock = DockStyle.Fill;
            pnlExerciseChart.Location = new Point(10, 49);
            pnlExerciseChart.Name = "pnlExerciseChart";
            pnlExerciseChart.Padding = new Padding(14);
            pnlExerciseChart.Size = new Size(932, 398);
            pnlExerciseChart.TabIndex = 2;
            // 
            // pnlExerciseBar
            // 
            pnlExerciseBar.AutoSize = true;
            pnlExerciseBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlExerciseBar.Controls.Add(lblExercise);
            pnlExerciseBar.Controls.Add(cmbExercise);
            pnlExerciseBar.Controls.Add(lblShow);
            pnlExerciseBar.Controls.Add(cmbMetric);
            pnlExerciseBar.Controls.Add(lblPr);
            pnlExerciseBar.Dock = DockStyle.Top;
            pnlExerciseBar.Location = new Point(10, 10);
            pnlExerciseBar.Name = "pnlExerciseBar";
            pnlExerciseBar.Size = new Size(932, 39);
            pnlExerciseBar.TabIndex = 3;
            // 
            // lblExercise
            // 
            lblExercise.AutoSize = true;
            lblExercise.Location = new Point(0, 6);
            lblExercise.Margin = new Padding(0, 6, 8, 0);
            lblExercise.Name = "lblExercise";
            lblExercise.Size = new Size(80, 28);
            lblExercise.TabIndex = 0;
            lblExercise.Text = "Exercise";
            // 
            // cmbExercise
            // 
            cmbExercise.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExercise.FormattingEnabled = true;
            cmbExercise.Location = new Point(88, 3);
            cmbExercise.Margin = new Padding(0, 3, 8, 0);
            cmbExercise.Name = "cmbExercise";
            cmbExercise.Size = new Size(240, 36);
            cmbExercise.TabIndex = 4;
            cmbExercise.SelectedIndexChanged += cmbExercise_SelectedIndexChanged;
            // 
            // lblShow
            // 
            lblShow.AutoSize = true;
            lblShow.Location = new Point(336, 6);
            lblShow.Margin = new Padding(0, 6, 8, 0);
            lblShow.Name = "lblShow";
            lblShow.Size = new Size(60, 28);
            lblShow.TabIndex = 5;
            lblShow.Text = "Show";
            // 
            // cmbMetric
            // 
            cmbMetric.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetric.FormattingEnabled = true;
            cmbMetric.Items.AddRange(new object[] { "Max weight (kg)", "Total volume (kg)" });
            cmbMetric.Location = new Point(404, 3);
            cmbMetric.Margin = new Padding(0, 3, 8, 0);
            cmbMetric.Name = "cmbMetric";
            cmbMetric.Size = new Size(180, 36);
            cmbMetric.TabIndex = 5;
            cmbMetric.SelectedIndexChanged += cmbMetric_SelectedIndexChanged;
            // 
            // lblPr
            // 
            lblPr.AutoSize = true;
            lblPr.Font = new Font("Segoe UI Semibold", 10F);
            lblPr.ForeColor = Color.FromArgb(22, 163, 74);
            lblPr.Location = new Point(592, 6);
            lblPr.Margin = new Padding(0, 6, 8, 0);
            lblPr.Name = "lblPr";
            lblPr.Size = new Size(0, 28);
            lblPr.TabIndex = 6;
            // 
            // tabBody
            // 
            tabBody.BackColor = Color.FromArgb(241, 245, 249);
            tabBody.Controls.Add(pnlBodyChart);
            tabBody.Controls.Add(listMetrics);
            tabBody.Controls.Add(pnlBodyBar);
            tabBody.Location = new Point(4, 37);
            tabBody.Name = "tabBody";
            tabBody.Padding = new Padding(10);
            tabBody.Size = new Size(952, 457);
            tabBody.TabIndex = 6;
            tabBody.Text = "Body weight";
            // 
            // pnlBodyChart
            // 
            pnlBodyChart.BackColor = Color.White;
            pnlBodyChart.Dock = DockStyle.Fill;
            pnlBodyChart.Location = new Point(10, 47);
            pnlBodyChart.Name = "pnlBodyChart";
            pnlBodyChart.Padding = new Padding(14);
            pnlBodyChart.Size = new Size(712, 400);
            pnlBodyChart.TabIndex = 7;
            // 
            // listMetrics
            // 
            listMetrics.Dock = DockStyle.Right;
            listMetrics.Font = new Font("Segoe UI", 10F);
            listMetrics.FormattingEnabled = true;
            listMetrics.Location = new Point(722, 47);
            listMetrics.Name = "listMetrics";
            listMetrics.Size = new Size(220, 400);
            listMetrics.TabIndex = 8;
            // 
            // pnlBodyBar
            // 
            pnlBodyBar.AutoSize = true;
            pnlBodyBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBodyBar.Controls.Add(lblMetricDate);
            pnlBodyBar.Controls.Add(dtpMetricDate);
            pnlBodyBar.Controls.Add(lblMetricWeight);
            pnlBodyBar.Controls.Add(nudMetricWeight);
            pnlBodyBar.Controls.Add(btnAddMetric);
            pnlBodyBar.Controls.Add(btnDeleteMetric);
            pnlBodyBar.Dock = DockStyle.Top;
            pnlBodyBar.Location = new Point(10, 10);
            pnlBodyBar.Name = "pnlBodyBar";
            pnlBodyBar.Size = new Size(932, 37);
            pnlBodyBar.TabIndex = 9;
            // 
            // lblMetricDate
            // 
            lblMetricDate.AutoSize = true;
            lblMetricDate.Location = new Point(0, 6);
            lblMetricDate.Margin = new Padding(0, 6, 8, 0);
            lblMetricDate.Name = "lblMetricDate";
            lblMetricDate.Size = new Size(53, 28);
            lblMetricDate.TabIndex = 0;
            lblMetricDate.Text = "Date";
            // 
            // dtpMetricDate
            // 
            dtpMetricDate.Format = DateTimePickerFormat.Short;
            dtpMetricDate.Location = new Point(61, 3);
            dtpMetricDate.Margin = new Padding(0, 3, 8, 0);
            dtpMetricDate.Name = "dtpMetricDate";
            dtpMetricDate.Size = new Size(130, 34);
            dtpMetricDate.TabIndex = 10;
            // 
            // lblMetricWeight
            // 
            lblMetricWeight.AutoSize = true;
            lblMetricWeight.Location = new Point(199, 6);
            lblMetricWeight.Margin = new Padding(0, 6, 8, 0);
            lblMetricWeight.Name = "lblMetricWeight";
            lblMetricWeight.Size = new Size(114, 28);
            lblMetricWeight.TabIndex = 11;
            lblMetricWeight.Text = "Weight (kg)";
            // 
            // nudMetricWeight
            // 
            nudMetricWeight.DecimalPlaces = 1;
            nudMetricWeight.Location = new Point(321, 3);
            nudMetricWeight.Margin = new Padding(0, 3, 8, 0);
            nudMetricWeight.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            nudMetricWeight.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            nudMetricWeight.Name = "nudMetricWeight";
            nudMetricWeight.Size = new Size(90, 34);
            nudMetricWeight.TabIndex = 11;
            nudMetricWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // btnAddMetric
            // 
            btnAddMetric.BackColor = Color.FromArgb(22, 163, 74);
            btnAddMetric.Cursor = Cursors.Hand;
            btnAddMetric.FlatAppearance.BorderSize = 0;
            btnAddMetric.FlatStyle = FlatStyle.Flat;
            btnAddMetric.Font = new Font("Segoe UI Semibold", 10F);
            btnAddMetric.ForeColor = Color.White;
            btnAddMetric.Location = new Point(419, 0);
            btnAddMetric.Margin = new Padding(0, 0, 8, 0);
            btnAddMetric.Name = "btnAddMetric";
            btnAddMetric.Size = new Size(80, 34);
            btnAddMetric.TabIndex = 12;
            btnAddMetric.Text = "Add";
            btnAddMetric.UseVisualStyleBackColor = false;
            btnAddMetric.Click += btnAddMetric_Click;
            // 
            // btnDeleteMetric
            // 
            btnDeleteMetric.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteMetric.Cursor = Cursors.Hand;
            btnDeleteMetric.FlatAppearance.BorderSize = 0;
            btnDeleteMetric.FlatStyle = FlatStyle.Flat;
            btnDeleteMetric.Font = new Font("Segoe UI Semibold", 10F);
            btnDeleteMetric.ForeColor = Color.White;
            btnDeleteMetric.Location = new Point(507, 0);
            btnDeleteMetric.Margin = new Padding(0, 0, 8, 0);
            btnDeleteMetric.Name = "btnDeleteMetric";
            btnDeleteMetric.Size = new Size(140, 34);
            btnDeleteMetric.TabIndex = 13;
            btnDeleteMetric.Text = "Delete selected";
            btnDeleteMetric.UseVisualStyleBackColor = false;
            btnDeleteMetric.Click += btnDeleteMetric_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 0, 8);
            lblTitle.Size = new Size(179, 62);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Progress";
            // 
            // ProgressForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 600);
            Controls.Add(tabsProgress);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "ProgressForm";
            Padding = new Padding(20);
            Text = "Progress";
            Load += ProgressForm_Load;
            tabsProgress.ResumeLayout(false);
            tabExercise.ResumeLayout(false);
            tabExercise.PerformLayout();
            pnlExerciseBar.ResumeLayout(false);
            pnlExerciseBar.PerformLayout();
            tabBody.ResumeLayout(false);
            tabBody.PerformLayout();
            pnlBodyBar.ResumeLayout(false);
            pnlBodyBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMetricWeight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabsProgress;
        private System.Windows.Forms.TabPage tabExercise;
        private System.Windows.Forms.Panel pnlExerciseChart;
        private System.Windows.Forms.FlowLayoutPanel pnlExerciseBar;
        private System.Windows.Forms.Label lblExercise;
        private System.Windows.Forms.ComboBox cmbExercise;
        private System.Windows.Forms.Label lblShow;
        private System.Windows.Forms.ComboBox cmbMetric;
        private System.Windows.Forms.Label lblPr;
        private System.Windows.Forms.TabPage tabBody;
        private System.Windows.Forms.Panel pnlBodyChart;
        private System.Windows.Forms.ListBox listMetrics;
        private System.Windows.Forms.FlowLayoutPanel pnlBodyBar;
        private System.Windows.Forms.Label lblMetricDate;
        private System.Windows.Forms.DateTimePicker dtpMetricDate;
        private System.Windows.Forms.Label lblMetricWeight;
        private System.Windows.Forms.NumericUpDown nudMetricWeight;
        private System.Windows.Forms.Button btnAddMetric;
        private System.Windows.Forms.Button btnDeleteMetric;
        private System.Windows.Forms.Label lblTitle;
    }
}
