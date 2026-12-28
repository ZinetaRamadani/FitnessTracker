#nullable disable
namespace FitnessTracker.Forms
{
    partial class DashboardForm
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
            pnlChartCard = new Panel();
            pnlSpacer = new Panel();
            pnlPrCard = new Panel();
            listPrs = new ListView();
            colPrExercise = new ColumnHeader();
            colPrBest = new ColumnHeader();
            colPrDate = new ColumnHeader();
            lblPrTitle = new Label();
            tblCards = new TableLayoutPanel();
            pnlCardWeek = new Panel();
            lblWeek = new Label();
            lblCardWeekCaption = new Label();
            pnlCardTotal = new Panel();
            lblTotal = new Label();
            lblCardTotalCaption = new Label();
            pnlCardVolume = new Panel();
            lblVolume = new Label();
            lblCardVolumeCaption = new Label();
            pnlCardStreak = new Panel();
            lblStreak = new Label();
            lblCardStreakCaption = new Label();
            pnlCardTop = new Panel();
            lblTop = new Label();
            lblCardTopCaption = new Label();
            lblTitle = new Label();
            pnlPrCard.SuspendLayout();
            tblCards.SuspendLayout();
            pnlCardWeek.SuspendLayout();
            pnlCardTotal.SuspendLayout();
            pnlCardVolume.SuspendLayout();
            pnlCardStreak.SuspendLayout();
            pnlCardTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlChartCard
            // 
            pnlChartCard.BackColor = Color.White;
            pnlChartCard.Dock = DockStyle.Fill;
            pnlChartCard.Location = new Point(20, 206);
            pnlChartCard.Name = "pnlChartCard";
            pnlChartCard.Padding = new Padding(14);
            pnlChartCard.Size = new Size(608, 374);
            pnlChartCard.TabIndex = 0;
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(628, 206);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 374);
            pnlSpacer.TabIndex = 1;
            // 
            // pnlPrCard
            // 
            pnlPrCard.BackColor = Color.White;
            pnlPrCard.Controls.Add(listPrs);
            pnlPrCard.Controls.Add(lblPrTitle);
            pnlPrCard.Dock = DockStyle.Right;
            pnlPrCard.Location = new Point(640, 206);
            pnlPrCard.Name = "pnlPrCard";
            pnlPrCard.Padding = new Padding(14);
            pnlPrCard.Size = new Size(340, 374);
            pnlPrCard.TabIndex = 2;
            // 
            // listPrs
            // 
            listPrs.BorderStyle = BorderStyle.None;
            listPrs.Columns.AddRange(new ColumnHeader[] { colPrExercise, colPrBest, colPrDate });
            listPrs.Dock = DockStyle.Fill;
            listPrs.Font = new Font("Segoe UI", 10F);
            listPrs.FullRowSelect = true;
            listPrs.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listPrs.Location = new Point(14, 46);
            listPrs.Name = "listPrs";
            listPrs.Size = new Size(312, 314);
            listPrs.TabIndex = 3;
            listPrs.UseCompatibleStateImageBehavior = false;
            listPrs.View = View.Details;
            // 
            // colPrExercise
            // 
            colPrExercise.Name = "colPrExercise";
            colPrExercise.Text = "Exercise";
            colPrExercise.Width = 150;
            // 
            // colPrBest
            // 
            colPrBest.Name = "colPrBest";
            colPrBest.Text = "Best (kg)";
            colPrBest.Width = 100;
            // 
            // colPrDate
            // 
            colPrDate.Name = "colPrDate";
            colPrDate.Text = "Date";
            colPrDate.Width = 170;
            // 
            // lblPrTitle
            // 
            lblPrTitle.Dock = DockStyle.Top;
            lblPrTitle.Font = new Font("Segoe UI Semibold", 10F);
            lblPrTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPrTitle.Location = new Point(14, 14);
            lblPrTitle.Name = "lblPrTitle";
            lblPrTitle.Size = new Size(312, 32);
            lblPrTitle.TabIndex = 4;
            lblPrTitle.Text = "Personal records";
            // 
            // tblCards
            // 
            tblCards.ColumnCount = 5;
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblCards.Controls.Add(pnlCardWeek, 0, 0);
            tblCards.Controls.Add(pnlCardTotal, 1, 0);
            tblCards.Controls.Add(pnlCardVolume, 2, 0);
            tblCards.Controls.Add(pnlCardStreak, 3, 0);
            tblCards.Controls.Add(pnlCardTop, 4, 0);
            tblCards.Dock = DockStyle.Top;
            tblCards.Location = new Point(20, 82);
            tblCards.Name = "tblCards";
            tblCards.RowCount = 1;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCards.Size = new Size(960, 124);
            tblCards.TabIndex = 4;
            // 
            // pnlCardWeek
            // 
            pnlCardWeek.BackColor = Color.White;
            pnlCardWeek.Controls.Add(lblWeek);
            pnlCardWeek.Controls.Add(lblCardWeekCaption);
            pnlCardWeek.Dock = DockStyle.Fill;
            pnlCardWeek.Location = new Point(0, 0);
            pnlCardWeek.Margin = new Padding(0, 0, 12, 12);
            pnlCardWeek.Name = "pnlCardWeek";
            pnlCardWeek.Padding = new Padding(14);
            pnlCardWeek.Size = new Size(180, 112);
            pnlCardWeek.TabIndex = 5;
            // 
            // lblWeek
            // 
            lblWeek.Dock = DockStyle.Fill;
            lblWeek.Font = new Font("Segoe UI Semibold", 22F);
            lblWeek.ForeColor = Color.FromArgb(37, 99, 235);
            lblWeek.Location = new Point(14, 38);
            lblWeek.Name = "lblWeek";
            lblWeek.Size = new Size(152, 60);
            lblWeek.TabIndex = 0;
            lblWeek.Text = "-";
            // 
            // lblCardWeekCaption
            // 
            lblCardWeekCaption.AutoEllipsis = true;
            lblCardWeekCaption.Dock = DockStyle.Top;
            lblCardWeekCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardWeekCaption.Location = new Point(14, 14);
            lblCardWeekCaption.Name = "lblCardWeekCaption";
            lblCardWeekCaption.Size = new Size(152, 24);
            lblCardWeekCaption.TabIndex = 1;
            lblCardWeekCaption.Text = "Workouts this week";
            // 
            // pnlCardTotal
            // 
            pnlCardTotal.BackColor = Color.White;
            pnlCardTotal.Controls.Add(lblTotal);
            pnlCardTotal.Controls.Add(lblCardTotalCaption);
            pnlCardTotal.Dock = DockStyle.Fill;
            pnlCardTotal.Location = new Point(192, 0);
            pnlCardTotal.Margin = new Padding(0, 0, 12, 12);
            pnlCardTotal.Name = "pnlCardTotal";
            pnlCardTotal.Padding = new Padding(14);
            pnlCardTotal.Size = new Size(180, 112);
            pnlCardTotal.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI Semibold", 22F);
            lblTotal.ForeColor = Color.FromArgb(37, 99, 235);
            lblTotal.Location = new Point(14, 38);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(152, 60);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "-";
            // 
            // lblCardTotalCaption
            // 
            lblCardTotalCaption.AutoEllipsis = true;
            lblCardTotalCaption.Dock = DockStyle.Top;
            lblCardTotalCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTotalCaption.Location = new Point(14, 14);
            lblCardTotalCaption.Name = "lblCardTotalCaption";
            lblCardTotalCaption.Size = new Size(152, 24);
            lblCardTotalCaption.TabIndex = 1;
            lblCardTotalCaption.Text = "Total workouts";
            // 
            // pnlCardVolume
            // 
            pnlCardVolume.BackColor = Color.White;
            pnlCardVolume.Controls.Add(lblVolume);
            pnlCardVolume.Controls.Add(lblCardVolumeCaption);
            pnlCardVolume.Dock = DockStyle.Fill;
            pnlCardVolume.Location = new Point(384, 0);
            pnlCardVolume.Margin = new Padding(0, 0, 12, 12);
            pnlCardVolume.Name = "pnlCardVolume";
            pnlCardVolume.Padding = new Padding(14);
            pnlCardVolume.Size = new Size(180, 112);
            pnlCardVolume.TabIndex = 7;
            // 
            // lblVolume
            // 
            lblVolume.Dock = DockStyle.Fill;
            lblVolume.Font = new Font("Segoe UI Semibold", 22F);
            lblVolume.ForeColor = Color.FromArgb(37, 99, 235);
            lblVolume.Location = new Point(14, 38);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new Size(152, 60);
            lblVolume.TabIndex = 0;
            lblVolume.Text = "-";
            // 
            // lblCardVolumeCaption
            // 
            lblCardVolumeCaption.AutoEllipsis = true;
            lblCardVolumeCaption.Dock = DockStyle.Top;
            lblCardVolumeCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardVolumeCaption.Location = new Point(14, 14);
            lblCardVolumeCaption.Name = "lblCardVolumeCaption";
            lblCardVolumeCaption.Size = new Size(152, 24);
            lblCardVolumeCaption.TabIndex = 1;
            lblCardVolumeCaption.Text = "Total volume (kg)";
            // 
            // pnlCardStreak
            // 
            pnlCardStreak.BackColor = Color.White;
            pnlCardStreak.Controls.Add(lblStreak);
            pnlCardStreak.Controls.Add(lblCardStreakCaption);
            pnlCardStreak.Dock = DockStyle.Fill;
            pnlCardStreak.Location = new Point(576, 0);
            pnlCardStreak.Margin = new Padding(0, 0, 12, 12);
            pnlCardStreak.Name = "pnlCardStreak";
            pnlCardStreak.Padding = new Padding(14);
            pnlCardStreak.Size = new Size(180, 112);
            pnlCardStreak.TabIndex = 8;
            // 
            // lblStreak
            // 
            lblStreak.Dock = DockStyle.Fill;
            lblStreak.Font = new Font("Segoe UI Semibold", 22F);
            lblStreak.ForeColor = Color.FromArgb(37, 99, 235);
            lblStreak.Location = new Point(14, 38);
            lblStreak.Name = "lblStreak";
            lblStreak.Size = new Size(152, 60);
            lblStreak.TabIndex = 0;
            lblStreak.Text = "-";
            // 
            // lblCardStreakCaption
            // 
            lblCardStreakCaption.AutoEllipsis = true;
            lblCardStreakCaption.Dock = DockStyle.Top;
            lblCardStreakCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardStreakCaption.Location = new Point(14, 14);
            lblCardStreakCaption.Name = "lblCardStreakCaption";
            lblCardStreakCaption.Size = new Size(152, 24);
            lblCardStreakCaption.TabIndex = 1;
            lblCardStreakCaption.Text = "Week streak";
            // 
            // pnlCardTop
            // 
            pnlCardTop.BackColor = Color.White;
            pnlCardTop.Controls.Add(lblTop);
            pnlCardTop.Controls.Add(lblCardTopCaption);
            pnlCardTop.Dock = DockStyle.Fill;
            pnlCardTop.Location = new Point(768, 0);
            pnlCardTop.Margin = new Padding(0, 0, 12, 12);
            pnlCardTop.Name = "pnlCardTop";
            pnlCardTop.Padding = new Padding(14);
            pnlCardTop.Size = new Size(180, 112);
            pnlCardTop.TabIndex = 9;
            // 
            // lblTop
            // 
            lblTop.Dock = DockStyle.Fill;
            lblTop.Font = new Font("Segoe UI Semibold", 14F);
            lblTop.ForeColor = Color.FromArgb(37, 99, 235);
            lblTop.Location = new Point(14, 38);
            lblTop.Name = "lblTop";
            lblTop.Size = new Size(152, 60);
            lblTop.TabIndex = 0;
            lblTop.Text = "-";
            // 
            // lblCardTopCaption
            // 
            lblCardTopCaption.AutoEllipsis = true;
            lblCardTopCaption.Dock = DockStyle.Top;
            lblCardTopCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTopCaption.Location = new Point(14, 14);
            lblCardTopCaption.Name = "lblCardTopCaption";
            lblCardTopCaption.Size = new Size(152, 24);
            lblCardTopCaption.TabIndex = 1;
            lblCardTopCaption.Text = "Favourite exercise";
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
            lblTitle.Size = new Size(221, 62);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Dashboard";
            // 
            // DashboardForm
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 600);
            Controls.Add(pnlChartCard);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlPrCard);
            Controls.Add(tblCards);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "DashboardForm";
            Padding = new Padding(20);
            Text = "Dashboard";
            Load += DashboardForm_Load;
            pnlPrCard.ResumeLayout(false);
            tblCards.ResumeLayout(false);
            pnlCardWeek.ResumeLayout(false);
            pnlCardTotal.ResumeLayout(false);
            pnlCardVolume.ResumeLayout(false);
            pnlCardStreak.ResumeLayout(false);
            pnlCardTop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlChartCard;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlPrCard;
        private System.Windows.Forms.ListView listPrs;
        private System.Windows.Forms.Label lblPrTitle;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private System.Windows.Forms.Panel pnlCardWeek;
        private System.Windows.Forms.Label lblWeek;
        private System.Windows.Forms.Label lblCardWeekCaption;
        private System.Windows.Forms.Panel pnlCardTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblCardTotalCaption;
        private System.Windows.Forms.Panel pnlCardVolume;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.Label lblCardVolumeCaption;
        private System.Windows.Forms.Panel pnlCardStreak;
        private System.Windows.Forms.Label lblStreak;
        private System.Windows.Forms.Label lblCardStreakCaption;
        private System.Windows.Forms.Panel pnlCardTop;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.Label lblCardTopCaption;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ColumnHeader colPrExercise;
        private System.Windows.Forms.ColumnHeader colPrBest;
        private System.Windows.Forms.ColumnHeader colPrDate;
    }
}
