namespace POEPART1_DESIGN
{
    partial class HOMEPAGE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HOMEPAGE));
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Location = new Point(362, 310);
            button1.Name = "button1";
            button1.Size = new Size(282, 44);
            button1.TabIndex = 0;
            button1.Text = "PROGRAMME MANAGER";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(413, 221);
            label1.Name = "label1";
            label1.Size = new Size(190, 20);
            label1.TabIndex = 1;
            label1.Text = "PLEASE SELECT YOUR ROLE";
            label1.Click += label1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.GradientActiveCaption;
            button2.ForeColor = SystemColors.Desktop;
            button2.Location = new Point(362, 417);
            button2.Name = "button2";
            button2.Size = new Size(282, 46);
            button2.TabIndex = 2;
            button2.Text = "PROGRAMME COORDINATOR";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.GradientActiveCaption;
            button3.Location = new Point(362, 548);
            button3.Name = "button3";
            button3.Size = new Size(282, 46);
            button3.TabIndex = 3;
            button3.Text = "LECTURER";
            button3.UseVisualStyleBackColor = false;
            // 
            // HOMEPAGE
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1047, 623);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "HOMEPAGE";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Button button2;
        private Button button3;
    }
}
