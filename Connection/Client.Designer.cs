namespace Test.Connection
{
    partial class Client
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            listBox1 = new ListBox();
            joinBtn = new Button();
            refreshBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(209, 64);
            label1.Name = "label1";
            label1.Size = new Size(84, 21);
            label1.TabIndex = 8;
            label1.Text = "Lobbies";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(209, 97);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(394, 289);
            listBox1.TabIndex = 7;
            // 
            // joinBtn
            // 
            joinBtn.FlatStyle = FlatStyle.Flat;
            joinBtn.Font = new Font("F1 2021 Display Regular", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            joinBtn.Location = new Point(369, 410);
            joinBtn.Name = "joinBtn";
            joinBtn.Size = new Size(75, 23);
            joinBtn.TabIndex = 9;
            joinBtn.Text = "Join";
            joinBtn.UseVisualStyleBackColor = true;
            joinBtn.Click += joinBtn_Click;
            // 
            // refreshBtn
            // 
            refreshBtn.FlatStyle = FlatStyle.Flat;
            refreshBtn.Font = new Font("F1 2021 Display Regular", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refreshBtn.Location = new Point(369, 67);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(75, 23);
            refreshBtn.TabIndex = 10;
            refreshBtn.Text = "Refresh";
            refreshBtn.UseVisualStyleBackColor = true;
            refreshBtn.Click += refreshBtn_Click;
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 450);
            Controls.Add(refreshBtn);
            Controls.Add(joinBtn);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Name = "Client";
            Text = "Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBox1;
        private Button joinBtn;
        private Button refreshBtn;
    }
}