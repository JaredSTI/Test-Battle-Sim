namespace Test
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
            MainLabel = new Label();
            Connectbtn = new Button();
            Hostbtn = new Button();
            Teambuilderbtn = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // MainLabel
            // 
            MainLabel.AutoSize = true;
            MainLabel.Font = new Font("F1 2021 Display Regular 2", 23.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MainLabel.Location = new Point(48, 34);
            MainLabel.Name = "MainLabel";
            MainLabel.Size = new Size(448, 32);
            MainLabel.TabIndex = 0;
            MainLabel.Text = "Battle SimGen 3 (LAN ONLY)";
            MainLabel.Click += label1_Click;
            // 
            // Connectbtn
            // 
            Connectbtn.BackColor = SystemColors.ControlLightLight;
            Connectbtn.FlatAppearance.BorderColor = Color.Black;
            Connectbtn.FlatAppearance.BorderSize = 2;
            Connectbtn.FlatStyle = FlatStyle.Flat;
            Connectbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Connectbtn.Location = new Point(96, 249);
            Connectbtn.Name = "Connectbtn";
            Connectbtn.Size = new Size(245, 71);
            Connectbtn.TabIndex = 2;
            Connectbtn.Text = "Connect";
            Connectbtn.UseVisualStyleBackColor = false;
            Connectbtn.Click += button2_Click;
            // 
            // Hostbtn
            // 
            Hostbtn.BackColor = SystemColors.ControlLightLight;
            Hostbtn.FlatAppearance.BorderColor = Color.Black;
            Hostbtn.FlatAppearance.BorderSize = 2;
            Hostbtn.FlatStyle = FlatStyle.Flat;
            Hostbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Hostbtn.Location = new Point(96, 143);
            Hostbtn.Name = "Hostbtn";
            Hostbtn.Size = new Size(245, 71);
            Hostbtn.TabIndex = 3;
            Hostbtn.Text = "Host";
            Hostbtn.UseVisualStyleBackColor = false;
            Hostbtn.Click += Hostbtn_Click;
            // 
            // Teambuilderbtn
            // 
            Teambuilderbtn.BackColor = SystemColors.ControlLightLight;
            Teambuilderbtn.FlatAppearance.BorderColor = Color.Black;
            Teambuilderbtn.FlatAppearance.BorderSize = 2;
            Teambuilderbtn.FlatStyle = FlatStyle.Flat;
            Teambuilderbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Teambuilderbtn.Location = new Point(96, 353);
            Teambuilderbtn.Name = "Teambuilderbtn";
            Teambuilderbtn.Size = new Size(245, 71);
            Teambuilderbtn.TabIndex = 4;
            Teambuilderbtn.Text = "Teambuilder";
            Teambuilderbtn.UseVisualStyleBackColor = false;
            Teambuilderbtn.Click += Teambuilderbtn_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(612, 223);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(394, 289);
            listBox1.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(612, 190);
            label1.Name = "label1";
            label1.Size = new Size(145, 21);
            label1.TabIndex = 6;
            label1.Text = "Current Team:";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlLightLight;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(96, 460);
            button1.Name = "button1";
            button1.Size = new Size(245, 71);
            button1.TabIndex = 7;
            button1.Text = "Battle Record/History";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 623);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(Teambuilderbtn);
            Controls.Add(Hostbtn);
            Controls.Add(Connectbtn);
            Controls.Add(MainLabel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MainLabel;
        private Button Connectbtn;
        private Button Hostbtn;
        private Button Teambuilderbtn;
        private ListBox listBox1;
        private Label label1;
        private Button button1;
    }
}
