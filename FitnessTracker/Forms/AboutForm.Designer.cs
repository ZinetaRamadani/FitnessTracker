#nullable disable
namespace FitnessTracker.Forms
{
    partial class AboutForm
    {
        /// <summary>Designer-generated layout. Edit visually in Visual Studio (double-click the form).</summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlCard = new Panel();
            rtbAbout = new RichTextBox();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 0, 8);
            lblTitle.Size = new Size(258, 62);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Help / About";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(rtbAbout);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(0, 62);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(14);
            pnlCard.Size = new Size(800, 538);
            pnlCard.TabIndex = 0;
            // 
            // rtbAbout
            // 
            rtbAbout.BackColor = Color.White;
            rtbAbout.BorderStyle = BorderStyle.None;
            rtbAbout.Dock = DockStyle.Fill;
            rtbAbout.Font = new Font("Segoe UI", 11F);
            rtbAbout.Location = new Point(14, 14);
            rtbAbout.Name = "rtbAbout";
            rtbAbout.ReadOnly = true;
            rtbAbout.Size = new Size(772, 510);
            rtbAbout.TabIndex = 0;
            rtbAbout.Text = "";
            // 
            // AboutForm
            // 
            ClientSize = new Size(800, 600);
            Controls.Add(pnlCard);
            Controls.Add(lblTitle);
            Name = "AboutForm";
            Text = "Help / About";
            Load += AboutForm_Load;
            pnlCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.RichTextBox rtbAbout;
    }
}
