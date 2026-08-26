namespace TitanVault.Forms
{
    partial class WelcomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Button btnStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMain = new Panel();
            labelTitle = new Label();
            labelDescription = new Label();
            btnStart = new Button();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.Transparent;
            panelMain.Controls.Add(labelTitle);
            panelMain.Controls.Add(labelDescription);
            panelMain.Controls.Add(btnStart);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1924, 1033);
            panelMain.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.Dock = DockStyle.Top;
            labelTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(232, 232, 240);
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(1924, 67);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "🔒 Добро пожаловать в TitanVault!";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDescription
            // 
            labelDescription.AccessibleRole = AccessibleRole.TitleBar;
            labelDescription.AllowDrop = true;
            labelDescription.Dock = DockStyle.Fill;
            labelDescription.Font = new Font("Segoe UI", 12F);
            labelDescription.ForeColor = Color.FromArgb(180, 180, 190);
            labelDescription.Location = new Point(0, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(1924, 966);
            labelDescription.TabIndex = 1;
            labelDescription.Text = "Вашим паролям надёжнее в TitanVault.\nСледуйте инструкциям и защитите не только свои пароли,\nно и важные документы, банковские карты\nи другую важную информацию.";
            labelDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(245, 166, 35);
            btnStart.Dock = DockStyle.Bottom;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnStart.ForeColor = Color.FromArgb(13, 13, 26);
            btnStart.Location = new Point(0, 966);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(1924, 67);
            btnStart.TabIndex = 2;
            btnStart.Text = "Начать";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(66, 69, 73);
            ClientSize = new Size(1924, 1033);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TitanVault";
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}