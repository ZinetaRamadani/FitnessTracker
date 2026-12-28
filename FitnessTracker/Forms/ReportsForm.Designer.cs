#nullable disable
namespace FitnessTracker.Forms
{
    partial class ReportsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            gridReport = new DataGridView();
            colExercise = new DataGridViewTextBoxColumn();
            colMuscle = new DataGridViewTextBoxColumn();
            colTimes = new DataGridViewTextBoxColumn();
            colMax = new DataGridViewTextBoxColumn();
            colVolume = new DataGridViewTextBoxColumn();
            pnlExport = new FlowLayoutPanel();
            btnExportWorkouts = new Button();
            btnExportExercises = new Button();
            btnImportExercises = new Button();
            pnlPeriod = new FlowLayoutPanel();
            lblPeriod = new Label();
            cmbPeriod = new ComboBox();
            lblSummary = new Label();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)gridReport).BeginInit();
            pnlExport.SuspendLayout();
            pnlPeriod.SuspendLayout();
            SuspendLayout();
            // 
            // gridReport
            // 
            gridReport.AllowUserToAddRows = false;
            gridReport.AllowUserToDeleteRows = false;
            gridReport.AllowUserToResizeRows = false;
            gridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReport.BackgroundColor = Color.White;
            gridReport.BorderStyle = BorderStyle.None;
            gridReport.ColumnHeadersHeight = 34;
            gridReport.Columns.AddRange(new DataGridViewColumn[] { colExercise, colMuscle, colTimes, colMax, colVolume });
            gridReport.Dock = DockStyle.Fill;
            gridReport.Location = new Point(20, 126);
            gridReport.MultiSelect = false;
            gridReport.Name = "gridReport";
            gridReport.ReadOnly = true;
            gridReport.RowHeadersVisible = false;
            gridReport.RowHeadersWidth = 62;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.Size = new Size(960, 394);
            gridReport.TabIndex = 0;
            // 
            // colExercise
            // 
            colExercise.DataPropertyName = "Exercise";
            colExercise.FillWeight = 200F;
            colExercise.HeaderText = "Exercise";
            colExercise.MinimumWidth = 60;
            colExercise.Name = "colExercise";
            colExercise.ReadOnly = true;
            colExercise.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colMuscle
            // 
            colMuscle.DataPropertyName = "MuscleGroup";
            colMuscle.FillWeight = 120F;
            colMuscle.HeaderText = "Muscle group";
            colMuscle.MinimumWidth = 60;
            colMuscle.Name = "colMuscle";
            colMuscle.ReadOnly = true;
            colMuscle.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colTimes
            // 
            colTimes.DataPropertyName = "TimesPerformed";
            colTimes.HeaderText = "Times performed";
            colTimes.MinimumWidth = 60;
            colTimes.Name = "colTimes";
            colTimes.ReadOnly = true;
            colTimes.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colMax
            // 
            colMax.DataPropertyName = "MaxWeightKg";
            dataGridViewCellStyle1.Format = "0.##";
            colMax.DefaultCellStyle = dataGridViewCellStyle1;
            colMax.HeaderText = "Max weight (kg)";
            colMax.MinimumWidth = 60;
            colMax.Name = "colMax";
            colMax.ReadOnly = true;
            colMax.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colVolume
            // 
            colVolume.DataPropertyName = "TotalVolume";
            dataGridViewCellStyle2.Format = "N0";
            colVolume.DefaultCellStyle = dataGridViewCellStyle2;
            colVolume.FillWeight = 120F;
            colVolume.HeaderText = "Total volume (kg)";
            colVolume.MinimumWidth = 60;
            colVolume.Name = "colVolume";
            colVolume.ReadOnly = true;
            colVolume.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // pnlExport
            // 
            pnlExport.Controls.Add(btnExportWorkouts);
            pnlExport.Controls.Add(btnExportExercises);
            pnlExport.Controls.Add(btnImportExercises);
            pnlExport.Dock = DockStyle.Bottom;
            pnlExport.Location = new Point(20, 520);
            pnlExport.Name = "pnlExport";
            pnlExport.Padding = new Padding(0, 12, 0, 0);
            pnlExport.Size = new Size(960, 60);
            pnlExport.TabIndex = 1;
            pnlExport.WrapContents = false;
            // 
            // btnExportWorkouts
            // 
            btnExportWorkouts.BackColor = Color.FromArgb(37, 99, 235);
            btnExportWorkouts.Cursor = Cursors.Hand;
            btnExportWorkouts.FlatAppearance.BorderSize = 0;
            btnExportWorkouts.FlatStyle = FlatStyle.Flat;
            btnExportWorkouts.Font = new Font("Segoe UI Semibold", 10F);
            btnExportWorkouts.ForeColor = Color.White;
            btnExportWorkouts.Location = new Point(0, 12);
            btnExportWorkouts.Margin = new Padding(0, 0, 8, 0);
            btnExportWorkouts.Name = "btnExportWorkouts";
            btnExportWorkouts.Size = new Size(160, 34);
            btnExportWorkouts.TabIndex = 2;
            btnExportWorkouts.Text = "Export workouts";
            btnExportWorkouts.UseVisualStyleBackColor = false;
            btnExportWorkouts.Click += btnExportWorkouts_Click;
            // 
            // btnExportExercises
            // 
            btnExportExercises.BackColor = Color.FromArgb(37, 99, 235);
            btnExportExercises.Cursor = Cursors.Hand;
            btnExportExercises.FlatAppearance.BorderSize = 0;
            btnExportExercises.FlatStyle = FlatStyle.Flat;
            btnExportExercises.Font = new Font("Segoe UI Semibold", 10F);
            btnExportExercises.ForeColor = Color.White;
            btnExportExercises.Location = new Point(168, 12);
            btnExportExercises.Margin = new Padding(0, 0, 8, 0);
            btnExportExercises.Name = "btnExportExercises";
            btnExportExercises.Size = new Size(160, 34);
            btnExportExercises.TabIndex = 3;
            btnExportExercises.Text = "Export exercises";
            btnExportExercises.UseVisualStyleBackColor = false;
            btnExportExercises.Click += btnExportExercises_Click;
            // 
            // btnImportExercises
            // 
            btnImportExercises.BackColor = Color.FromArgb(22, 163, 74);
            btnImportExercises.Cursor = Cursors.Hand;
            btnImportExercises.FlatAppearance.BorderSize = 0;
            btnImportExercises.FlatStyle = FlatStyle.Flat;
            btnImportExercises.Font = new Font("Segoe UI Semibold", 10F);
            btnImportExercises.ForeColor = Color.White;
            btnImportExercises.Location = new Point(336, 12);
            btnImportExercises.Margin = new Padding(0, 0, 8, 0);
            btnImportExercises.Name = "btnImportExercises";
            btnImportExercises.Size = new Size(160, 34);
            btnImportExercises.TabIndex = 4;
            btnImportExercises.Text = "Import exercises";
            btnImportExercises.UseVisualStyleBackColor = false;
            btnImportExercises.Click += btnImportExercises_Click;
            // 
            // pnlPeriod
            // 
            pnlPeriod.Controls.Add(lblPeriod);
            pnlPeriod.Controls.Add(cmbPeriod);
            pnlPeriod.Controls.Add(lblSummary);
            pnlPeriod.Dock = DockStyle.Top;
            pnlPeriod.Location = new Point(20, 82);
            pnlPeriod.Name = "pnlPeriod";
            pnlPeriod.Size = new Size(960, 44);
            pnlPeriod.TabIndex = 5;
            pnlPeriod.WrapContents = false;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(0, 6);
            lblPeriod.Margin = new Padding(0, 6, 8, 0);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(68, 28);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "Period";
            // 
            // cmbPeriod
            // 
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.FormattingEnabled = true;
            cmbPeriod.Items.AddRange(new object[] { "Last 7 days", "Last 30 days", "Last 90 days", "All time" });
            cmbPeriod.Location = new Point(76, 3);
            cmbPeriod.Margin = new Padding(0, 3, 8, 0);
            cmbPeriod.Name = "cmbPeriod";
            cmbPeriod.Size = new Size(160, 36);
            cmbPeriod.TabIndex = 6;
            cmbPeriod.SelectedIndexChanged += cmbPeriod_SelectedIndexChanged;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI Semibold", 10F);
            lblSummary.Location = new Point(244, 6);
            lblSummary.Margin = new Padding(0, 6, 8, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(0, 28);
            lblSummary.TabIndex = 7;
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
            lblTitle.Size = new Size(163, 62);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Reports";
            // 
            // ReportsForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 600);
            Controls.Add(gridReport);
            Controls.Add(pnlExport);
            Controls.Add(pnlPeriod);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "ReportsForm";
            Padding = new Padding(20);
            Text = "Reports";
            Load += ReportsForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridReport).EndInit();
            pnlExport.ResumeLayout(false);
            pnlPeriod.ResumeLayout(false);
            pnlPeriod.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridReport;
        private System.Windows.Forms.FlowLayoutPanel pnlExport;
        private System.Windows.Forms.Button btnExportWorkouts;
        private System.Windows.Forms.Button btnExportExercises;
        private System.Windows.Forms.Button btnImportExercises;
        private System.Windows.Forms.FlowLayoutPanel pnlPeriod;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.ComboBox cmbPeriod;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExercise;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMuscle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTimes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVolume;
    }
}
