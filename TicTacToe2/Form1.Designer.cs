
namespace TicTacToe2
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
            C3 = new Button();
            C2 = new Button();
            C1 = new Button();
            B3 = new Button();
            B2 = new Button();
            B1 = new Button();
            A3 = new Button();
            A2 = new Button();
            A1 = new Button();
            newGameBtn = new Button();
            resetBtn = new Button();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            player1Label = new Label();
            playerOLabel = new Label();
            exitBtn = new Button();
            turnLbl = new Label();
            turnHeaderLbl = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(C3);
            panel1.Controls.Add(C2);
            panel1.Controls.Add(C1);
            panel1.Controls.Add(B3);
            panel1.Controls.Add(B2);
            panel1.Controls.Add(B1);
            panel1.Controls.Add(A3);
            panel1.Controls.Add(A2);
            panel1.Controls.Add(A1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(450, 450);
            panel1.TabIndex = 1;
            // 
            // C3
            // 
            C3.Font = new Font("Segoe UI", 24F);
            C3.Location = new Point(300, 300);
            C3.Name = "C3";
            C3.Size = new Size(150, 150);
            C3.TabIndex = 8;
            C3.UseVisualStyleBackColor = true;
            C3.Click += button_click;
            // 
            // C2
            // 
            C2.Font = new Font("Segoe UI", 24F);
            C2.Location = new Point(150, 300);
            C2.Name = "C2";
            C2.Size = new Size(150, 150);
            C2.TabIndex = 7;
            C2.UseVisualStyleBackColor = true;
            C2.Click += button_click;
            // 
            // C1
            // 
            C1.Font = new Font("Segoe UI", 24F);
            C1.Location = new Point(0, 300);
            C1.Name = "C1";
            C1.Size = new Size(150, 150);
            C1.TabIndex = 6;
            C1.UseVisualStyleBackColor = true;
            C1.Click += button_click;
            // 
            // B3
            // 
            B3.Font = new Font("Segoe UI", 24F);
            B3.Location = new Point(300, 150);
            B3.Name = "B3";
            B3.Size = new Size(150, 150);
            B3.TabIndex = 5;
            B3.UseVisualStyleBackColor = true;
            B3.Click += button_click;
            // 
            // B2
            // 
            B2.Font = new Font("Segoe UI", 24F);
            B2.Location = new Point(150, 150);
            B2.Name = "B2";
            B2.Size = new Size(150, 150);
            B2.TabIndex = 4;
            B2.UseVisualStyleBackColor = true;
            B2.Click += button_click;
            // 
            // B1
            // 
            B1.Font = new Font("Segoe UI", 24F);
            B1.Location = new Point(0, 150);
            B1.Name = "B1";
            B1.Size = new Size(150, 150);
            B1.TabIndex = 3;
            B1.UseVisualStyleBackColor = true;
            B1.Click += button_click;
            // 
            // A3
            // 
            A3.Font = new Font("Segoe UI", 24F);
            A3.Location = new Point(300, 0);
            A3.Name = "A3";
            A3.Size = new Size(150, 150);
            A3.TabIndex = 2;
            A3.UseVisualStyleBackColor = true;
            A3.Click += button_click;
            // 
            // A2
            // 
            A2.Font = new Font("Segoe UI", 24F);
            A2.Location = new Point(150, 0);
            A2.Name = "A2";
            A2.Size = new Size(150, 150);
            A2.TabIndex = 1;
            A2.UseVisualStyleBackColor = true;
            A2.Click += button_click;
            // 
            // A1
            // 
            A1.Font = new Font("Segoe UI", 24F);
            A1.Location = new Point(0, 0);
            A1.Name = "A1";
            A1.Size = new Size(150, 150);
            A1.TabIndex = 0;
            A1.UseVisualStyleBackColor = true;
            A1.Click += button_click;
            // 
            // newGameBtn
            // 
            newGameBtn.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            newGameBtn.Location = new Point(486, 312);
            newGameBtn.Name = "newGameBtn";
            newGameBtn.Size = new Size(140, 50);
            newGameBtn.TabIndex = 9;
            newGameBtn.Text = "New Game";
            newGameBtn.UseVisualStyleBackColor = true;
            newGameBtn.Click += newGameBtn_Click;
            // 
            // resetBtn
            // 
            resetBtn.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resetBtn.Location = new Point(632, 312);
            resetBtn.Name = "resetBtn";
            resetBtn.Size = new Size(140, 50);
            resetBtn.TabIndex = 10;
            resetBtn.Text = "Reset";
            resetBtn.UseVisualStyleBackColor = true;
            resetBtn.Click += resetBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Cyan;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(550, 36);
            label1.Name = "label1";
            label1.Size = new Size(151, 30);
            label1.TabIndex = 11;
            label1.Text = "Overall Winner";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Red;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(632, 77);
            label3.Name = "label3";
            label3.Size = new Size(91, 30);
            label3.TabIndex = 13;
            label3.Text = "Player O";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(0, 192, 0);
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(515, 77);
            label4.MinimumSize = new Size(91, 30);
            label4.Name = "label4";
            label4.Size = new Size(91, 30);
            label4.TabIndex = 14;
            label4.Text = "Player X";
            // 
            // player1Label
            // 
            player1Label.AutoSize = true;
            player1Label.BackColor = Color.White;
            player1Label.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            player1Label.Location = new Point(515, 107);
            player1Label.MinimumSize = new Size(91, 30);
            player1Label.Name = "player1Label";
            player1Label.Size = new Size(91, 30);
            player1Label.TabIndex = 15;
            player1Label.Text = "0";
            player1Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // playerOLabel
            // 
            playerOLabel.AutoSize = true;
            playerOLabel.BackColor = Color.White;
            playerOLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            playerOLabel.Location = new Point(632, 107);
            playerOLabel.MinimumSize = new Size(91, 30);
            playerOLabel.Name = "playerOLabel";
            playerOLabel.Size = new Size(91, 30);
            playerOLabel.TabIndex = 16;
            playerOLabel.Text = "0";
            playerOLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // exitBtn
            // 
            exitBtn.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitBtn.Location = new Point(550, 368);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(150, 50);
            exitBtn.TabIndex = 17;
            exitBtn.Text = "Exit";
            exitBtn.UseVisualStyleBackColor = true;
            exitBtn.Click += exitBtn_Click;
            // 
            // turnLbl
            // 
            turnLbl.AutoSize = true;
            turnLbl.BackColor = Color.White;
            turnLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            turnLbl.Location = new Point(550, 226);
            turnLbl.MinimumSize = new Size(150, 30);
            turnLbl.Name = "turnLbl";
            turnLbl.Size = new Size(150, 30);
            turnLbl.TabIndex = 19;
            turnLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // turnHeaderLbl
            // 
            turnHeaderLbl.AutoSize = true;
            turnHeaderLbl.BackColor = Color.Cyan;
            turnHeaderLbl.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            turnHeaderLbl.Location = new Point(550, 189);
            turnHeaderLbl.MinimumSize = new Size(150, 30);
            turnHeaderLbl.Name = "turnHeaderLbl";
            turnHeaderLbl.Size = new Size(150, 37);
            turnHeaderLbl.TabIndex = 18;
            turnHeaderLbl.Text = "Turn";
            turnHeaderLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 480);
            Controls.Add(turnLbl);
            Controls.Add(turnHeaderLbl);
            Controls.Add(exitBtn);
            Controls.Add(playerOLabel);
            Controls.Add(player1Label);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(resetBtn);
            Controls.Add(newGameBtn);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel panel1;
        private Button A2;
        private Button A1;
        private Button C3;
        private Button C2;
        private Button C1;
        private Button B3;
        private Button B2;
        private Button B1;
        private Button A3;
        private Button newGameBtn;
        private Button resetBtn;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label player1Label;
        private Label playerOLabel;
        private Button exitBtn;
        private Label turnLbl;
        private Label turnHeaderLbl;
    }
}
