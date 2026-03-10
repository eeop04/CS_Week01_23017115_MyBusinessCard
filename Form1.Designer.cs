namespace MyBusinessCard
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("맑은 고딕", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 129);
            button1.Location = new Point(72, 322);
            button1.Name = "button1";
            button1.Size = new Size(120, 50);
            button1.TabIndex = 0;
            button1.Text = "사진 변경";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point, 129);
            button2.ForeColor = Color.Transparent;
            button2.Location = new Point(285, 349);
            button2.Name = "button2";
            button2.Size = new Size(120, 50);
            button2.TabIndex = 1;
            button2.Text = "Git";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Chocolate;
            button3.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            button3.ForeColor = Color.Lime;
            button3.Location = new Point(521, 375);
            button3.Name = "button3";
            button3.Size = new Size(250, 50);
            button3.TabIndex = 2;
            button3.Text = "배경 색상 변경";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 24F, FontStyle.Regular, GraphicsUnit.Point, 129);
            label1.Location = new Point(285, 70);
            label1.Name = "label1";
            label1.Size = new Size(271, 45);
            label1.TabIndex = 3;
            label1.Text = "23017115 이재훈";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 24F);
            label2.ForeColor = Color.CornflowerBlue;
            label2.Location = new Point(285, 135);
            label2.Name = "label2";
            label2.Size = new Size(154, 45);
            label2.TabIndex = 4;
            label2.Text = "컴퓨터sw";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 24F);
            label3.ForeColor = Color.Crimson;
            label3.Location = new Point(285, 200);
            label3.Name = "label3";
            label3.Size = new Size(379, 45);
            label3.TabIndex = 5;
            label3.Text = "jaehuni1303@gmail.com";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 24F);
            label4.ForeColor = Color.Fuchsia;
            label4.Location = new Point(285, 265);
            label4.Name = "label4";
            label4.Size = new Size(244, 45);
            label4.TabIndex = 6;
            label4.Text = "010-4345-5309";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.profile1;
            pictureBox1.Location = new Point(47, 85);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(165, 209);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.MouseEnter += pictureBox1_MouseEnter;
            pictureBox1.MouseLeave += pictureBox1_MouseLeave;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
    }
}
