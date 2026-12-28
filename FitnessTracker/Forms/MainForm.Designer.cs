#nullable disable
namespace FitnessTracker.Forms
{
    partial class MainForm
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnProgress = new System.Windows.Forms.Button();
            this.btnWorkouts = new System.Windows.Forms.Button();
            this.btnExercises = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 0;
            //
            // pnlSidebar
            //
            this.pnlSidebar.Controls.Add(this.btnAbout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnProgress);
            this.pnlSidebar.Controls.Add(this.btnWorkouts);
            this.pnlSidebar.Controls.Add(this.btnExercises);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(220, 600);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.TabIndex = 1;
            //
            // btnAbout
            //
            this.btnAbout.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnAbout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAbout.FlatAppearance.BorderSize = 0;
            this.btnAbout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAbout.ForeColor = System.Drawing.Color.White;
            this.btnAbout.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnAbout.Size = new System.Drawing.Size(220, 50);
            this.btnAbout.TabStop = false;
            this.btnAbout.Text = "Help / About";
            this.btnAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbout.UseVisualStyleBackColor = false;
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.TabIndex = 2;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 50);
            this.btnReports.TabStop = false;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Name = "btnReports";
            this.btnReports.TabIndex = 3;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            //
            // btnProgress
            //
            this.btnProgress.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProgress.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProgress.FlatAppearance.BorderSize = 0;
            this.btnProgress.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProgress.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProgress.ForeColor = System.Drawing.Color.White;
            this.btnProgress.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnProgress.Size = new System.Drawing.Size(220, 50);
            this.btnProgress.TabStop = false;
            this.btnProgress.Text = "Progress";
            this.btnProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProgress.UseVisualStyleBackColor = false;
            this.btnProgress.Name = "btnProgress";
            this.btnProgress.TabIndex = 4;
            this.btnProgress.Click += new System.EventHandler(this.btnProgress_Click);
            //
            // btnWorkouts
            //
            this.btnWorkouts.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnWorkouts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWorkouts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnWorkouts.FlatAppearance.BorderSize = 0;
            this.btnWorkouts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnWorkouts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWorkouts.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnWorkouts.ForeColor = System.Drawing.Color.White;
            this.btnWorkouts.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnWorkouts.Size = new System.Drawing.Size(220, 50);
            this.btnWorkouts.TabStop = false;
            this.btnWorkouts.Text = "Workouts";
            this.btnWorkouts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWorkouts.UseVisualStyleBackColor = false;
            this.btnWorkouts.Name = "btnWorkouts";
            this.btnWorkouts.TabIndex = 5;
            this.btnWorkouts.Click += new System.EventHandler(this.btnWorkouts_Click);
            //
            // btnExercises
            //
            this.btnExercises.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnExercises.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExercises.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExercises.FlatAppearance.BorderSize = 0;
            this.btnExercises.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnExercises.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExercises.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnExercises.ForeColor = System.Drawing.Color.White;
            this.btnExercises.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnExercises.Size = new System.Drawing.Size(220, 50);
            this.btnExercises.TabStop = false;
            this.btnExercises.Text = "Exercises";
            this.btnExercises.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExercises.UseVisualStyleBackColor = false;
            this.btnExercises.Name = "btnExercises";
            this.btnExercises.TabIndex = 6;
            this.btnExercises.Click += new System.EventHandler(this.btnExercises_Click);
            //
            // btnDashboard
            //
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 50);
            this.btnDashboard.TabStop = false;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.TabIndex = 7;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            //
            // lblBrand
            //
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblBrand.Size = new System.Drawing.Size(220, 110);
            this.lblBrand.Text = "FITNESS\nTRACKER";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Name = "lblBrand";
            //
            // MainForm
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(960, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker";
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnProgress;
        private System.Windows.Forms.Button btnWorkouts;
        private System.Windows.Forms.Button btnExercises;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label lblBrand;
    }
}
