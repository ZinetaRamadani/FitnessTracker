#nullable disable
namespace FitnessTracker.Forms
{
    partial class ExercisesForm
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
            gridExercises = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colMuscle = new DataGridViewTextBoxColumn();
            colEquipment = new DataGridViewTextBoxColumn();
            pnlToolbar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            txtSearch = new TextBox();
            cmbMuscle = new ComboBox();
            lblCount = new Label();
            lblTitle = new Label();
            tmrSearch = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)gridExercises).BeginInit();
            pnlToolbar.SuspendLayout();
            SuspendLayout();
            // 
            // gridExercises
            // 
            gridExercises.AllowUserToAddRows = false;
            gridExercises.AllowUserToDeleteRows = false;
            gridExercises.AllowUserToResizeRows = false;
            gridExercises.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridExercises.BackgroundColor = Color.White;
            gridExercises.BorderStyle = BorderStyle.None;
            gridExercises.ColumnHeadersHeight = 34;
            gridExercises.Columns.AddRange(new DataGridViewColumn[] { colName, colMuscle, colEquipment });
            gridExercises.Dock = DockStyle.Fill;
            gridExercises.Location = new Point(20, 130);
            gridExercises.MultiSelect = false;
            gridExercises.Name = "gridExercises";
            gridExercises.ReadOnly = true;
            gridExercises.RowHeadersVisible = false;
            gridExercises.RowHeadersWidth = 62;
            gridExercises.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridExercises.Size = new Size(960, 478);
            gridExercises.TabIndex = 0;
            gridExercises.CellDoubleClick += gridExercises_CellDoubleClick;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.FillWeight = 200F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 60;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.SortMode = DataGridViewColumnSortMode.Programmatic;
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
            // colEquipment
            // 
            colEquipment.DataPropertyName = "Equipment";
            colEquipment.FillWeight = 120F;
            colEquipment.HeaderText = "Equipment";
            colEquipment.MinimumWidth = 60;
            colEquipment.Name = "colEquipment";
            colEquipment.ReadOnly = true;
            colEquipment.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(cmbMuscle);
            pnlToolbar.Controls.Add(lblCount);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(20, 82);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(960, 48);
            pnlToolbar.TabIndex = 1;
            pnlToolbar.WrapContents = false;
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
            txtSearch.PlaceholderText = "Search name or equipment...";
            txtSearch.Size = new Size(220, 34);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbMuscle
            // 
            cmbMuscle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMuscle.FormattingEnabled = true;
            cmbMuscle.Location = new Point(598, 4);
            cmbMuscle.Margin = new Padding(0, 4, 8, 0);
            cmbMuscle.Name = "cmbMuscle";
            cmbMuscle.Size = new Size(150, 36);
            cmbMuscle.TabIndex = 6;
            cmbMuscle.SelectedIndexChanged += cmbMuscle_SelectedIndexChanged;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCount.Location = new Point(756, 6);
            lblCount.Margin = new Padding(0, 6, 8, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(116, 28);
            lblCount.TabIndex = 7;
            lblCount.Text = "0 exercise(s)";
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
            lblTitle.Size = new Size(184, 62);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Exercises";
            // 
            // tmrSearch
            // 
            tmrSearch.Interval = 250;
            tmrSearch.Tick += tmrSearch_Tick;
            // 
            // ExercisesForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 628);
            Controls.Add(gridExercises);
            Controls.Add(pnlToolbar);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "ExercisesForm";
            Padding = new Padding(20);
            Text = "Exercises";
            Load += ExercisesForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridExercises).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridExercises;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbMuscle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMuscle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEquipment;
        private System.Windows.Forms.Timer tmrSearch;
    }
}
