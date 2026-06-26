namespace Lab1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            buttonSL1 = new Button();
            progressBarSL1 = new ProgressBar();
            labelSL1 = new Label();
            panel3 = new Panel();
            buttonSL2 = new Button();
            progressBarSL2 = new ProgressBar();
            labelSL2 = new Label();
            labelSL3 = new Label();
            progressBarSL3 = new ProgressBar();
            buttonSL3 = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            buttonST1 = new Button();
            progressBarST1 = new ProgressBar();
            labelST1 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(buttonSL1);
            panel1.Controls.Add(progressBarSL1);
            panel1.Controls.Add(labelSL1);
            panel1.Location = new Point(12, 90);
            panel1.Name = "panel1";
            panel1.Size = new Size(376, 96);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // buttonSL1
            // 
            buttonSL1.Location = new Point(279, 13);
            buttonSL1.Name = "buttonSL1";
            buttonSL1.Size = new Size(81, 74);
            buttonSL1.TabIndex = 2;
            buttonSL1.Text = "ON";
            buttonSL1.UseVisualStyleBackColor = true;
            buttonSL1.Click += buttonSL1_Click;
            // 
            // progressBarSL1
            // 
            progressBarSL1.ForeColor = Color.Yellow;
            progressBarSL1.Location = new Point(12, 58);
            progressBarSL1.Name = "progressBarSL1";
            progressBarSL1.Size = new Size(261, 29);
            progressBarSL1.TabIndex = 1;
            // 
            // labelSL1
            // 
            labelSL1.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL1.Location = new Point(12, 13);
            labelSL1.Name = "labelSL1";
            labelSL1.Size = new Size(242, 42);
            labelSL1.TabIndex = 0;
            labelSL1.Text = "Smart Light #1";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.None;
            panel3.BackColor = Color.Gray;
            panel3.Controls.Add(buttonSL2);
            panel3.Controls.Add(progressBarSL2);
            panel3.Controls.Add(labelSL2);
            panel3.Location = new Point(12, 254);
            panel3.Name = "panel3";
            panel3.Size = new Size(376, 96);
            panel3.TabIndex = 3;
            // 
            // buttonSL2
            // 
            buttonSL2.Location = new Point(279, 13);
            buttonSL2.Name = "buttonSL2";
            buttonSL2.Size = new Size(81, 74);
            buttonSL2.TabIndex = 2;
            buttonSL2.Text = "ON";
            buttonSL2.UseVisualStyleBackColor = true;
            buttonSL2.Click += buttonSL2_Click;
            // 
            // progressBarSL2
            // 
            progressBarSL2.ForeColor = Color.Yellow;
            progressBarSL2.Location = new Point(12, 58);
            progressBarSL2.Name = "progressBarSL2";
            progressBarSL2.Size = new Size(261, 29);
            progressBarSL2.TabIndex = 1;
            // 
            // labelSL2
            // 
            labelSL2.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL2.Location = new Point(12, 13);
            labelSL2.Name = "labelSL2";
            labelSL2.Size = new Size(242, 42);
            labelSL2.TabIndex = 0;
            labelSL2.Text = "Smart Light #2";
            // 
            // labelSL3
            // 
            labelSL3.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL3.Location = new Point(12, 13);
            labelSL3.Name = "labelSL3";
            labelSL3.Size = new Size(242, 42);
            labelSL3.TabIndex = 0;
            labelSL3.Text = "Smart Light #3";
            // 
            // progressBarSL3
            // 
            progressBarSL3.ForeColor = Color.Yellow;
            progressBarSL3.Location = new Point(12, 58);
            progressBarSL3.Name = "progressBarSL3";
            progressBarSL3.Size = new Size(261, 29);
            progressBarSL3.TabIndex = 1;
            // 
            // buttonSL3
            // 
            buttonSL3.Location = new Point(279, 13);
            buttonSL3.Name = "buttonSL3";
            buttonSL3.Size = new Size(81, 74);
            buttonSL3.TabIndex = 2;
            buttonSL3.Text = "ON";
            buttonSL3.UseVisualStyleBackColor = true;
            buttonSL3.Click += buttonSL3_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackColor = SystemColors.ControlDarkDark;
            panel2.Controls.Add(buttonSL3);
            panel2.Controls.Add(progressBarSL3);
            panel2.Controls.Add(labelSL3);
            panel2.Location = new Point(412, 90);
            panel2.Name = "panel2";
            panel2.Size = new Size(376, 96);
            panel2.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.None;
            panel4.BackColor = SystemColors.GradientInactiveCaption;
            panel4.Controls.Add(buttonST1);
            panel4.Controls.Add(progressBarST1);
            panel4.Controls.Add(labelST1);
            panel4.Location = new Point(412, 254);
            panel4.Name = "panel4";
            panel4.Size = new Size(376, 96);
            panel4.TabIndex = 4;
            // 
            // buttonST1
            // 
            buttonST1.Location = new Point(279, 13);
            buttonST1.Name = "buttonST1";
            buttonST1.Size = new Size(81, 74);
            buttonST1.TabIndex = 2;
            buttonST1.Text = "ON";
            buttonST1.UseVisualStyleBackColor = true;
            buttonST1.Click += buttonST1_Click;
            // 
            // progressBarST1
            // 
            progressBarST1.ForeColor = Color.DodgerBlue;
            progressBarST1.Location = new Point(12, 58);
            progressBarST1.Maximum = 30;
            progressBarST1.Minimum = 16;
            progressBarST1.Name = "progressBarST1";
            progressBarST1.Size = new Size(261, 29);
            progressBarST1.TabIndex = 1;
            progressBarST1.Value = 16;
            // 
            // labelST1
            // 
            labelST1.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelST1.Location = new Point(12, 13);
            labelST1.Name = "labelST1";
            labelST1.Size = new Size(261, 42);
            labelST1.TabIndex = 0;
            labelST1.Text = "Smart Thermostat #1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(800, 450);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonSL1;
        private ProgressBar progressBarSL1;
        private Label labelSL1;
        private Panel panel3;
        private Button buttonSL2;
        private ProgressBar progressBarSL2;
        private Label labelSL2;
        private Label labelSL3;
        private ProgressBar progressBarSL3;
        private Button buttonSL3;
        private Panel panel2;
        private Panel panel4;
        private Button buttonST1;
        private ProgressBar progressBarST1;
        private Label labelST1;
    }
}
