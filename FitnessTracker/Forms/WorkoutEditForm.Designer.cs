#nullable disable
namespace FitnessTracker.Forms
{
    partial class WorkoutEditForm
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
            gridEntries = new DataGridView();
            colExercise = new DataGridViewTextBoxColumn();
            colSets = new DataGridViewTextBoxColumn();
            colReps = new DataGridViewTextBoxColumn();
            colWeight = new DataGridViewTextBoxColumn();
            colVolume = new DataGridViewTextBoxColumn();
            pnlBottom = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            lblTotal = new Label();
            pnlAdd = new FlowLayoutPanel();
            lblExercise = new Label();
            cmbExercise = new ComboBox();
            lblSets = new Label();
            nudSets = new NumericUpDown();
            lblReps = new Label();
            nudReps = new NumericUpDown();
            lblWeight = new Label();
            nudWeight = new NumericUpDown();
            btnAddEntry = new Button();
            btnRemoveEntry = new Button();
            pnlMaster = new FlowLayoutPanel();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblDuration = new Label();
            nudDuration = new NumericUpDown();
            lblNotes = new Label();
            txtNotes = new TextBox();
            ((System.ComponentModel.ISupportInitialize)gridEntries).BeginInit();
            pnlBottom.SuspendLayout();
            pnlAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReps).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            pnlMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            SuspendLayout();
            // 
            // gridEntries
            // 
            gridEntries.AllowUserToAddRows = false;
            gridEntries.AllowUserToDeleteRows = false;
            gridEntries.AllowUserToResizeRows = false;
            gridEntries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridEntries.BackgroundColor = Color.White;
            gridEntries.BorderStyle = BorderStyle.None;
            gridEntries.ColumnHeadersHeight = 34;
            gridEntries.Columns.AddRange(new DataGridViewColumn[] { colExercise, colSets, colReps, colWeight, colVolume });
            gridEntries.Dock = DockStyle.Fill;
            gridEntries.Location = new Point(0, 204);
            gridEntries.MultiSelect = false;
            gridEntries.Name = "gridEntries";
            gridEntries.ReadOnly = true;
            gridEntries.RowHeadersVisible = false;
            gridEntries.RowHeadersWidth = 62;
            gridEntries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntries.Size = new Size(820, 360);
            gridEntries.TabIndex = 0;
            // 
            // colExercise
            // 
            colExercise.DataPropertyName = "Exercise";
            colExercise.FillWeight = 250F;
            colExercise.HeaderText = "Exercise";
            colExercise.MinimumWidth = 60;
            colExercise.Name = "colExercise";
            colExercise.ReadOnly = true;
            colExercise.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colSets
            // 
            colSets.DataPropertyName = "Sets";
            colSets.FillWeight = 80F;
            colSets.HeaderText = "Sets";
            colSets.MinimumWidth = 60;
            colSets.Name = "colSets";
            colSets.ReadOnly = true;
            colSets.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colReps
            // 
            colReps.DataPropertyName = "Reps";
            colReps.FillWeight = 80F;
            colReps.HeaderText = "Reps";
            colReps.MinimumWidth = 60;
            colReps.Name = "colReps";
            colReps.ReadOnly = true;
            colReps.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colWeight
            // 
            colWeight.DataPropertyName = "WeightKg";
            dataGridViewCellStyle1.Format = "0.##";
            colWeight.DefaultCellStyle = dataGridViewCellStyle1;
            colWeight.HeaderText = "Weight (kg)";
            colWeight.MinimumWidth = 60;
            colWeight.Name = "colWeight";
            colWeight.ReadOnly = true;
            colWeight.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // colVolume
            // 
            colVolume.DataPropertyName = "Volume";
            dataGridViewCellStyle2.Format = "N0";
            colVolume.DefaultCellStyle = dataGridViewCellStyle2;
            colVolume.HeaderText = "Volume (kg)";
            colVolume.MinimumWidth = 60;
            colVolume.Name = "colVolume";
            colVolume.ReadOnly = true;
            colVolume.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Controls.Add(lblTotal);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.FlowDirection = FlowDirection.RightToLeft;
            pnlBottom.Location = new Point(0, 564);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(16, 10, 8, 0);
            pnlBottom.Size = new Size(820, 56);
            pnlBottom.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(100, 116, 139);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(688, 10);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(540, 10);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 34);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save workout";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 10F);
            lblTotal.Location = new Point(277, 16);
            lblTotal.Margin = new Padding(0, 6, 8, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(255, 28);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "0 exercise(s), volume: 0 kg";
            // 
            // pnlAdd
            // 
            pnlAdd.Controls.Add(lblExercise);
            pnlAdd.Controls.Add(cmbExercise);
            pnlAdd.Controls.Add(lblSets);
            pnlAdd.Controls.Add(nudSets);
            pnlAdd.Controls.Add(lblReps);
            pnlAdd.Controls.Add(nudReps);
            pnlAdd.Controls.Add(lblWeight);
            pnlAdd.Controls.Add(nudWeight);
            pnlAdd.Controls.Add(btnAddEntry);
            pnlAdd.Controls.Add(btnRemoveEntry);
            pnlAdd.Dock = DockStyle.Top;
            pnlAdd.Location = new Point(0, 100);
            pnlAdd.Name = "pnlAdd";
            pnlAdd.Padding = new Padding(16, 6, 16, 0);
            pnlAdd.Size = new Size(820, 104);
            pnlAdd.TabIndex = 4;
            // 
            // lblExercise
            // 
            lblExercise.AutoSize = true;
            lblExercise.Location = new Point(16, 12);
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
            cmbExercise.Location = new Point(104, 9);
            cmbExercise.Margin = new Padding(0, 3, 8, 0);
            cmbExercise.Name = "cmbExercise";
            cmbExercise.Size = new Size(190, 36);
            cmbExercise.TabIndex = 5;
            // 
            // lblSets
            // 
            lblSets.AutoSize = true;
            lblSets.Location = new Point(302, 12);
            lblSets.Margin = new Padding(0, 6, 8, 0);
            lblSets.Name = "lblSets";
            lblSets.Size = new Size(48, 28);
            lblSets.TabIndex = 6;
            lblSets.Text = "Sets";
            // 
            // nudSets
            // 
            nudSets.Location = new Point(358, 9);
            nudSets.Margin = new Padding(0, 3, 8, 0);
            nudSets.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSets.Name = "nudSets";
            nudSets.Size = new Size(60, 34);
            nudSets.TabIndex = 6;
            nudSets.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblReps
            // 
            lblReps.AutoSize = true;
            lblReps.Location = new Point(426, 12);
            lblReps.Margin = new Padding(0, 6, 8, 0);
            lblReps.Name = "lblReps";
            lblReps.Size = new Size(53, 28);
            lblReps.TabIndex = 7;
            lblReps.Text = "Reps";
            // 
            // nudReps
            // 
            nudReps.Location = new Point(487, 9);
            nudReps.Margin = new Padding(0, 3, 8, 0);
            nudReps.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudReps.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudReps.Name = "nudReps";
            nudReps.Size = new Size(70, 34);
            nudReps.TabIndex = 7;
            nudReps.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(565, 12);
            lblWeight.Margin = new Padding(0, 6, 8, 0);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(114, 28);
            lblWeight.TabIndex = 8;
            lblWeight.Text = "Weight (kg)";
            // 
            // nudWeight
            // 
            nudWeight.DecimalPlaces = 1;
            pnlAdd.SetFlowBreak(nudWeight, true);
            nudWeight.Increment = new decimal(new int[] { 25, 0, 0, 65536 });
            nudWeight.Location = new Point(687, 9);
            nudWeight.Margin = new Padding(0, 3, 8, 0);
            nudWeight.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(85, 34);
            nudWeight.TabIndex = 8;
            // 
            // btnAddEntry
            // 
            btnAddEntry.BackColor = Color.FromArgb(22, 163, 74);
            btnAddEntry.Cursor = Cursors.Hand;
            btnAddEntry.FlatAppearance.BorderSize = 0;
            btnAddEntry.FlatStyle = FlatStyle.Flat;
            btnAddEntry.Font = new Font("Segoe UI Semibold", 10F);
            btnAddEntry.ForeColor = Color.White;
            btnAddEntry.Location = new Point(16, 43);
            btnAddEntry.Margin = new Padding(0, 0, 8, 0);
            btnAddEntry.Name = "btnAddEntry";
            btnAddEntry.Size = new Size(130, 34);
            btnAddEntry.TabIndex = 9;
            btnAddEntry.Text = "Add exercise";
            btnAddEntry.UseVisualStyleBackColor = false;
            btnAddEntry.Click += btnAddEntry_Click;
            // 
            // btnRemoveEntry
            // 
            btnRemoveEntry.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveEntry.Cursor = Cursors.Hand;
            btnRemoveEntry.FlatAppearance.BorderSize = 0;
            btnRemoveEntry.FlatStyle = FlatStyle.Flat;
            btnRemoveEntry.Font = new Font("Segoe UI Semibold", 10F);
            btnRemoveEntry.ForeColor = Color.White;
            btnRemoveEntry.Location = new Point(154, 43);
            btnRemoveEntry.Margin = new Padding(0, 0, 8, 0);
            btnRemoveEntry.Name = "btnRemoveEntry";
            btnRemoveEntry.Size = new Size(150, 34);
            btnRemoveEntry.TabIndex = 10;
            btnRemoveEntry.Text = "Remove selected";
            btnRemoveEntry.UseVisualStyleBackColor = false;
            btnRemoveEntry.Click += btnRemoveEntry_Click;
            // 
            // pnlMaster
            // 
            pnlMaster.Controls.Add(lblDate);
            pnlMaster.Controls.Add(dtpDate);
            pnlMaster.Controls.Add(lblDuration);
            pnlMaster.Controls.Add(nudDuration);
            pnlMaster.Controls.Add(lblNotes);
            pnlMaster.Controls.Add(txtNotes);
            pnlMaster.Dock = DockStyle.Top;
            pnlMaster.Location = new Point(0, 0);
            pnlMaster.Name = "pnlMaster";
            pnlMaster.Padding = new Padding(16, 14, 16, 0);
            pnlMaster.Size = new Size(820, 100);
            pnlMaster.TabIndex = 11;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(16, 20);
            lblDate.Margin = new Padding(0, 6, 8, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(53, 28);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(77, 17);
            dtpDate.Margin = new Padding(0, 3, 8, 0);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 34);
            dtpDate.TabIndex = 12;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Location = new Point(225, 20);
            lblDuration.Margin = new Padding(0, 6, 8, 0);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(139, 28);
            lblDuration.TabIndex = 13;
            lblDuration.Text = "Duration (min)";
            // 
            // nudDuration
            // 
            pnlMaster.SetFlowBreak(nudDuration, true);
            nudDuration.Location = new Point(372, 17);
            nudDuration.Margin = new Padding(0, 3, 8, 0);
            nudDuration.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(80, 34);
            nudDuration.TabIndex = 13;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(16, 57);
            lblNotes.Margin = new Padding(0, 6, 8, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(64, 28);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(88, 54);
            txtNotes.Margin = new Padding(0, 3, 8, 0);
            txtNotes.MaxLength = 300;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(360, 34);
            txtNotes.TabIndex = 14;
            // 
            // WorkoutEditForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            CancelButton = btnCancel;
            ClientSize = new Size(820, 620);
            Controls.Add(gridEntries);
            Controls.Add(pnlBottom);
            Controls.Add(pnlAdd);
            Controls.Add(pnlMaster);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WorkoutEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Workout";
            ((System.ComponentModel.ISupportInitialize)gridEntries).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            pnlAdd.ResumeLayout(false);
            pnlAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSets).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReps).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            pnlMaster.ResumeLayout(false);
            pnlMaster.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView gridEntries;
        private System.Windows.Forms.FlowLayoutPanel pnlBottom;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.FlowLayoutPanel pnlAdd;
        private System.Windows.Forms.Label lblExercise;
        private System.Windows.Forms.ComboBox cmbExercise;
        private System.Windows.Forms.Label lblSets;
        private System.Windows.Forms.NumericUpDown nudSets;
        private System.Windows.Forms.Label lblReps;
        private System.Windows.Forms.NumericUpDown nudReps;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.NumericUpDown nudWeight;
        private System.Windows.Forms.Button btnAddEntry;
        private System.Windows.Forms.Button btnRemoveEntry;
        private System.Windows.Forms.FlowLayoutPanel pnlMaster;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown nudDuration;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExercise;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReps;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVolume;
    }
}
