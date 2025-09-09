using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POEPART1_DESIGN
{
    public partial class PROGRAMME_COORDINATOR : Form
    {
        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(PROGRAMME_COORDINATOR));
            tableLayoutPanel1 = new TableLayoutPanel();
            label13 = new Label();
            label2 = new Label();
            label5 = new Label();
            label8 = new Label();
            label9 = new Label();
            button1 = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            button2 = new Button();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label10 = new Label();
            label11 = new Label();
            label14 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            label12 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            button3 = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.9729729F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57.0270271F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 192F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 169F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 127F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 192F));
            tableLayoutPanel1.Controls.Add(label10, 5, 0);
            tableLayoutPanel1.Controls.Add(label8, 3, 0);
            tableLayoutPanel1.Controls.Add(label5, 2, 0);
            tableLayoutPanel1.Controls.Add(label2, 1, 0);
            tableLayoutPanel1.Controls.Add(label13, 0, 0);
            tableLayoutPanel1.Controls.Add(label9, 4, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 5, 1);
            tableLayoutPanel1.Location = new Point(23, 339);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(982, 125);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += this.tableLayoutPanel1_Paint;
            // 
            // label13
            // 
            label13.BackColor = SystemColors.ActiveCaption;
            label13.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(3, 0);
            label13.Name = "label13";
            label13.Size = new Size(123, 53);
            label13.TabIndex = 16;
            label13.Text = "CLAIM ID";
            // 
            // label2
            // 
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(132, 0);
            label2.Name = "label2";
            label2.Size = new Size(118, 53);
            label2.TabIndex = 1;
            label2.Text = "LECTURER NAME";
            // 
            // label5
            // 
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(304, 0);
            label5.Name = "label5";
            label5.Size = new Size(125, 50);
            label5.TabIndex = 17;
            label5.Text = "DATE APPROVED";
            // 
            // label8
            // 
            label8.BackColor = SystemColors.ActiveCaption;
            label8.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(496, 0);
            label8.Name = "label8";
            label8.Size = new Size(91, 53);
            label8.TabIndex = 18;
            label8.Text = "AMOUNT";
            // 
            // label9
            // 
            label9.BackColor = SystemColors.ActiveCaption;
            label9.Location = new Point(665, 0);
            label9.Name = "label9";
            label9.Size = new Size(111, 53);
            label9.TabIndex = 19;
            label9.Text = "STATUS";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(1, 3);
            button1.Name = "button1";
            button1.Size = new Size(161, 22);
            button1.TabIndex = 20;
            button1.Text = "APPROVE";
            button1.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 6;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42.9729729F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57.0270271F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 192F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 169F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 167F));
            tableLayoutPanel2.Controls.Add(button2, 5, 1);
            tableLayoutPanel2.Controls.Add(label1, 3, 0);
            tableLayoutPanel2.Controls.Add(label3, 2, 0);
            tableLayoutPanel2.Controls.Add(label4, 1, 0);
            tableLayoutPanel2.Controls.Add(label6, 0, 0);
            tableLayoutPanel2.Controls.Add(label7, 4, 0);
            tableLayoutPanel2.Controls.Add(button1, 5, 0);
            tableLayoutPanel2.Location = new Point(792, 65);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(164, 57);
            tableLayoutPanel2.TabIndex = 21;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(1, 31);
            button2.Name = "button2";
            button2.Size = new Size(161, 23);
            button2.TabIndex = 20;
            button2.Text = "REJECT";
            button2.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(-320, 0);
            label1.Name = "label1";
            label1.Size = new Size(91, 28);
            label1.TabIndex = 18;
            label1.Text = "AMOUNT";
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(-512, 0);
            label3.Name = "label3";
            label3.Size = new Size(125, 28);
            label3.TabIndex = 17;
            label3.Text = "DATE APPROVED";
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ActiveCaption;
            label4.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(-218, 0);
            label4.Name = "label4";
            label4.Size = new Size(1, 28);
            label4.TabIndex = 1;
            label4.Text = "LECTURER NAME";
            // 
            // label6
            // 
            label6.BackColor = SystemColors.ActiveCaption;
            label6.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(1, 28);
            label6.TabIndex = 16;
            label6.Text = "Claim ID";
            // 
            // label7
            // 
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Location = new Point(-151, 0);
            label7.Name = "label7";
            label7.Size = new Size(111, 28);
            label7.TabIndex = 19;
            label7.Text = "STATUS";
            // 
            // label10
            // 
            label10.BackColor = SystemColors.ActiveCaption;
            label10.Location = new Point(792, 0);
            label10.Name = "label10";
            label10.Size = new Size(111, 53);
            label10.TabIndex = 22;
            label10.Text = "ACTION";
            // 
            // label11
            // 
            label11.BackColor = SystemColors.ActiveCaption;
            label11.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(361, 130);
            label11.Name = "label11";
            label11.Size = new Size(357, 33);
            label11.TabIndex = 1;
            label11.Text = "PROGRAMME COORDINATOR";
            // 
            // label14
            // 
            label14.BackColor = SystemColors.ActiveCaption;
            label14.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(26, 531);
            label14.Name = "label14";
            label14.Size = new Size(191, 27);
            label14.TabIndex = 10;
            label14.Text = "OTHER CLAIMS";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.23432F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.76568F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanel3.Controls.Add(label12, 3, 0);
            tableLayoutPanel3.Controls.Add(label15, 2, 0);
            tableLayoutPanel3.Controls.Add(label16, 1, 0);
            tableLayoutPanel3.Controls.Add(label17, 0, 0);
            tableLayoutPanel3.Location = new Point(26, 561);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(702, 142);
            tableLayoutPanel3.TabIndex = 9;
            // 
            // label12
            // 
            label12.BackColor = SystemColors.ActiveCaption;
            label12.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(544, 0);
            label12.Name = "label12";
            label12.Size = new Size(155, 71);
            label12.TabIndex = 18;
            label12.Text = "DOCUMENTATION";
            // 
            // label15
            // 
            label15.BackColor = SystemColors.ActiveCaption;
            label15.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(344, 0);
            label15.Name = "label15";
            label15.Size = new Size(194, 71);
            label15.TabIndex = 17;
            label15.Text = "STATUS";
            // 
            // label16
            // 
            label16.BackColor = SystemColors.ActiveCaption;
            label16.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(150, 0);
            label16.Name = "label16";
            label16.Size = new Size(188, 71);
            label16.TabIndex = 16;
            label16.Text = "MODULE CODE";
            // 
            // label17
            // 
            label17.BackColor = SystemColors.ActiveCaption;
            label17.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(3, 0);
            label17.Name = "label17";
            label17.Size = new Size(141, 71);
            label17.TabIndex = 7;
            label17.Text = "LECTURER NAME";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(774, 724);
            button3.Name = "button3";
            button3.Size = new Size(203, 75);
            button3.TabIndex = 11;
            button3.Text = "DONE";
            button3.UseVisualStyleBackColor = false;
            // 
            // PROGRAMME_COORDINATOR
            // 
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1050, 884);
            Controls.Add(button3);
            Controls.Add(label14);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(label11);
            Controls.Add(tableLayoutPanel1);
            Name = "PROGRAMME_COORDINATOR";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        /* public PROGRAMME_COORDINATOR()
{
InitializeComponent();
}

private void InitializeComponent()
{
ComponentResourceManager resources = new ComponentResourceManager(typeof(PROGRAMME_COORDINATOR));
SuspendLayout();
// 
// PROGRAMME_COORDINATOR
// 
BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
BackgroundImageLayout = ImageLayout.Center;
ClientSize = new Size(1010, 890);
Name = "PROGRAMME_COORDINATOR";
ResumeLayout(false);

}*/
    }
}
