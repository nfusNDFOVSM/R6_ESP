namespace EmptyProject
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMain;
        private Label lblTitle;
        private Label lblSub;
        private Label lblLoading;
        private ProgressBar progressBar1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlMain = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            lblLoading = new Label();
            progressBar1 = new ProgressBar();

            SuspendLayout();

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 10);
            ClientSize = new Size(880, 550);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Empty Project";

            // pnlMain
            pnlMain.BackColor = Color.FromArgb(12, 12, 12);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Controls.Add(lblSub);
            pnlMain.Controls.Add(lblLoading);
            pnlMain.Controls.Add(progressBar1);

            // lblTitle
            lblTitle.AutoSize = false;
            lblTitle.Text = "Empty Project";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(290, 160);
            lblTitle.Size = new Size(300, 40);

            // lblSub
            lblSub.AutoSize = false;
            lblSub.Text = "GitHub Loader";
            lblSub.Font = new Font("Segoe UI", 10F);
            lblSub.ForeColor = Color.Gray;
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSub.Location = new Point(290, 205);
            lblSub.Size = new Size(300, 30);

            // lblLoading
            lblLoading.AutoSize = false;
            lblLoading.Text = "Downloading files...";
            lblLoading.Font = new Font("Segoe UI", 12F);
            lblLoading.ForeColor = Color.White;
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            lblLoading.Location = new Point(290, 260);
            lblLoading.Size = new Size(300, 30);

            // progressBar1
            progressBar1.Location = new Point(335, 305);
            progressBar1.Size = new Size(210, 14);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 25;

            Controls.Add(pnlMain);

            ResumeLayout(false);
        }
    }
}