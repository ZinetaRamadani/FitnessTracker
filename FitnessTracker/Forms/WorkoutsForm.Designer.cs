#nullable disable
namespace FitnessTracker.Forms
{
    partial class WorkoutsForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            gridWorkouts = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colDuration = new DataGridViewTextBoxColumn();
            colCount = new DataGridViewTextBoxColumn();
            colExercises = new DataGridViewTextBoxColumn();
            colVolume = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            pnlToolbar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            txtSearch = new TextBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnClear = new Button();
            lblCount = new Label();
            lblTitle = new Label();
            tmrSearch = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)gridWorkouts).BeginInit();
            pnlToolbar.SuspendLayout();
            SuspendLayout();
            // 
            // gridWorkouts
            // 
            gridWorkouts.AllowUserToAddRows = false;
            gridWorkouts.AllowUserToDeleteRows = false;
            gridWorkouts.AllowUserToResizeRows = false;
            gridWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridWorkouts.BackgroundColor = Color.White;
            gridWorkouts.BorderStyle = BorderStyle.None;
            gridWorkouts.ColumnHeadersHeight = 34;
            gridWorkouts.Columns.AddRange(new DataGridViewColumn[] { colDate, colDuration, colCount, colExercises, colVolume, colNotes });
            gridWorkouts.Dock = DockStyle.Fill;
            gridWorkouts.Location = new Point(20, 166);
            gridWorkouts.MultiSelect = false;
            gridWorkouts.Name = "gridWorkouts";
            gridWorkouts.ReadOnly = true;
            gridWorkouts.RowHeadersVisible = false;
            gridWorkouts.RowHeadersWidth = 62;
            gridWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridWorkouts.Size = new Size(960, 414);
            gridWorkouts.TabIndex = 0;
            gridWorkouts.CellDoubleClick += gridWorkouts_CellDoubleClick;
            // 
            // colDate
            // 
            colDate.DataPropertyName = "Date";
            dataGridViewCellStyle1.Format = "dd MMM yyyy";
            colDate.DefaultCellStyle = dataGridViewCellStyle1;
            colDate.FillWeight = 130F;
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 60;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colDuration
            // 
            colDuration.DataPropertyName = "DurationMinutes";
            colDuration.HeaderText = "Duration (min)";
            colDuration.MinimumWidth = 60;
            colDuration.Name = "colDuration";
            colDuration.ReadOnly = true;
            colDuration.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colCount
            // 
            colCount.DataPropertyName = "ExerciseCount";
            colCount.FillWeight = 90F;
            colCount.HeaderText = "Count";
            colCount.MinimumWidth = 60;
            colCount.Name = "colCount";
            colCount.ReadOnly = true;
            colCount.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colExercises
            // 
            colExercises.DataPropertyName = "Exercises";
            colExercises.FillWeight = 300F;
            colExercises.HeaderText = "Exercises";
            colExercises.MinimumWidth = 60;
            colExercises.Name = "colExercises";
            colExercises.ReadOnly = true;
            colExercises.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colVolume
            // 
            colVolume.DataPropertyName = "TotalVolume";
            dataGridViewCellStyle2.Format = "N0";
            colVolume.DefaultCellStyle = dataGridViewCellStyle2;
            colVolume.HeaderText = "Volume (kg)";
            colVolume.MinimumWidth = 60;
            colVolume.Name = "colVolume";
            colVolume.ReadOnly = true;
            colVolume.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colNotes
            // 
            colNotes.DataPropertyName = "Notes";
            colNotes.FillWeight = 200F;
            colNotes.HeaderText = "Notes";
            colNotes.MinimumWidth = 60;
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            colNotes.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(lblFrom);
            pnlToolbar.Controls.Add(dtpFrom);
            pnlToolbar.Controls.Add(lblTo);
            pnlToolbar.Controls.Add(dtpTo);
            pnlToolbar.Controls.Add(btnClear);
            pnlToolbar.Controls.Add(lblCount);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(20, 82);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 0, 0, 8);
            pnlToolbar.Size = new Size(960, 84);
            pnlToolbar.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(71, 85, 105);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI Semibold", 10F);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(118, 0);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 34);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(236, 0);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 34);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(370, 4);
            txtSearch.Margin = new Padding(16, 4, 8, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search exercise or notes...";
            txtSearch.Size = new Size(200, 34);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(578, 6);
            lblFrom.Margin = new Padding(0, 6, 8, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(58, 28);
            lblFrom.TabIndex = 6;
            lblFrom.Text = "From";
            // 
            // dtpFrom
            // 
            dtpFrom.Checked = false;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(644, 4);
            dtpFrom.Margin = new Padding(0, 4, 8, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.ShowCheckBox = true;
            dtpFrom.Size = new Size(140, 34);
            dtpFrom.TabIndex = 6;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(792, 6);
            lblTo.Margin = new Padding(0, 6, 8, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(32, 28);
            lblTo.TabIndex = 7;
            lblTo.Text = "To";
            // 
            // dtpTo
            // 
            dtpTo.Checked = false;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(0, 42);
            dtpTo.Margin = new Padding(0, 4, 8, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.ShowCheckBox = true;
            dtpTo.Size = new Size(140, 34);
            dtpTo.TabIndex = 7;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10F);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(148, 38);
            btnClear.Margin = new Padding(0, 0, 8, 0);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear filters";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCount.Location = new Point(276, 44);
            lblCount.Margin = new Padding(0, 6, 8, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(121, 28);
            lblCount.TabIndex = 9;
            lblCount.Text = "0 workout(s)";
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
            lblTitle.Size = new Size(198, 62);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Workouts";
            // 
            // tmrSearch
            // 
            tmrSearch.Interval = 250;
            tmrSearch.Tick += tmrSearch_Tick;
            // 
            // WorkoutsForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 600);
            Controls.Add(gridWorkouts);
            Controls.Add(pnlToolbar);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "WorkoutsForm";
            Padding = new Padding(20);
            Text = "Workouts";
            Load += WorkoutsForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridWorkouts).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridWorkouts;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExercises;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVolume;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.Timer tmrSearch;
    }
}
