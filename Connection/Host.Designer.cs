namespace Test.Connection
{
    partial class Host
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
            HostingLabel = new Label();
            totalPlayers = new Label();
            StartBtn = new Button();
            SuspendLayout();
            // 
            // HostingLabel
            // 
            HostingLabel.AutoSize = true;
            HostingLabel.Font = new Font("Formula1 Display-Regular", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HostingLabel.Location = new Point(340, 213);
            HostingLabel.Name = "HostingLabel";
            HostingLabel.Size = new Size(121, 25);
            HostingLabel.TabIndex = 0;
            HostingLabel.Text = "Waiting...";
            // 
            // totalPlayers
            // 
            totalPlayers.AutoSize = true;
            totalPlayers.Font = new Font("Formula1 Display-Regular", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalPlayers.Location = new Point(301, 249);
            totalPlayers.Name = "totalPlayers";
            totalPlayers.Size = new Size(0, 25);
            totalPlayers.TabIndex = 1;
            // 
            // StartBtn
            // 
            StartBtn.FlatStyle = FlatStyle.Flat;
            StartBtn.Font = new Font("F1 2021 Display Regular", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StartBtn.Location = new Point(355, 334);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(75, 23);
            StartBtn.TabIndex = 2;
            StartBtn.Text = "Start";
            StartBtn.UseVisualStyleBackColor = true;
            StartBtn.Click += StartBtn_Click;
            // 
            // Host
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(StartBtn);
            Controls.Add(totalPlayers);
            Controls.Add(HostingLabel);
            Name = "Host";
            Text = "Host";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label HostingLabel;
        private Label totalPlayers;
        private Button StartBtn;
    }
}