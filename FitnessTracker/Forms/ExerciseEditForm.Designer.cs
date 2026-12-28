#nullable disable
namespace FitnessTracker.Forms
{
    partial class ExerciseEditForm
    {
        /// <summary>Designer-generated layout. Edit visually in Visual Studio (double-click the form).</summary>
        private void InitializeComponent()
        {
            tableFields = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblMuscle = new Label();
            cmbMuscle = new ComboBox();
            lblEquipment = new Label();
            txtEquipment = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            tableFields.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tableFields
            // 
            tableFields.ColumnCount = 2;
            tableFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tableFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableFields.Controls.Add(lblName, 0, 0);
            tableFields.Controls.Add(txtName, 1, 0);
            tableFields.Controls.Add(lblMuscle, 0, 1);
            tableFields.Controls.Add(cmbMuscle, 1, 1);
            tableFields.Controls.Add(lblEquipment, 0, 2);
            tableFields.Controls.Add(txtEquipment, 1, 2);
            tableFields.Dock = DockStyle.Top;
            tableFields.Location = new Point(0, 0);
            tableFields.Name = "tableFields";
            tableFields.Padding = new Padding(20, 20, 20, 0);
            tableFields.RowCount = 3;
            tableFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableFields.Size = new Size(420, 150);
            tableFields.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 26);
            lblName.Margin = new Padding(0, 6, 8, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(77, 28);
            lblName.TabIndex = 0;
            lblName.Text = "Name *";
            // 
            // txtName
            // 
            txtName.Location = new Point(138, 23);
            txtName.MaxLength = 80;
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 34);
            txtName.TabIndex = 0;
            // 
            // lblMuscle
            // 
            lblMuscle.AutoSize = true;
            lblMuscle.Location = new Point(20, 66);
            lblMuscle.Margin = new Padding(0, 6, 8, 0);
            lblMuscle.Name = "lblMuscle";
            lblMuscle.Size = new Size(79, 34);
            lblMuscle.TabIndex = 1;
            lblMuscle.Text = "Muscle group *";
            // 
            // cmbMuscle
            // 
            cmbMuscle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMuscle.FormattingEnabled = true;
            cmbMuscle.Location = new Point(138, 63);
            cmbMuscle.Name = "cmbMuscle";
            cmbMuscle.Size = new Size(250, 36);
            cmbMuscle.TabIndex = 1;
            // 
            // lblEquipment
            // 
            lblEquipment.AutoSize = true;
            lblEquipment.Location = new Point(20, 106);
            lblEquipment.Margin = new Padding(0, 6, 8, 0);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(107, 28);
            lblEquipment.TabIndex = 2;
            lblEquipment.Text = "Equipment";
            // 
            // txtEquipment
            // 
            txtEquipment.Location = new Point(138, 103);
            txtEquipment.MaxLength = 60;
            txtEquipment.Name = "txtEquipment";
            txtEquipment.Size = new Size(250, 34);
            txtEquipment.TabIndex = 2;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.FlowDirection = FlowDirection.RightToLeft;
            pnlButtons.Location = new Point(0, 194);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Padding = new Padding(16, 10, 8, 0);
            pnlButtons.Size = new Size(420, 56);
            pnlButtons.TabIndex = 3;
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
            btnCancel.Location = new Point(288, 10);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 1;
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
            btnSave.Location = new Point(180, 10);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 34);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // ExerciseEditForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            CancelButton = btnCancel;
            ClientSize = new Size(420, 250);
            Controls.Add(tableFields);
            Controls.Add(pnlButtons);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ExerciseEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exercise";
            tableFields.ResumeLayout(false);
            tableFields.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableFields;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblMuscle;
        private System.Windows.Forms.ComboBox cmbMuscle;
        private System.Windows.Forms.Label lblEquipment;
        private System.Windows.Forms.TextBox txtEquipment;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
