namespace Test.Windows
{
    partial class HostBattle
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
            gradientPanel2 = new GradientPanel();
            weatherBox = new PictureBox();
            StartBtn = new Button();
            picOwnSprite = new PictureBox();
            panelPlayer = new GradientPanel();
            picPlayerType = new PixelPictureBox();
            lblPlayerHp = new Label();
            hpPlayer = new ProgressBar();
            lblPlayerName = new Label();
            gradientPanel1 = new GradientPanel();
            ownBallSprite = new PictureBox();
            enemyBallSprite = new PictureBox();
            picEnemySprite = new PictureBox();
            panelEnemy = new GradientPanel();
            picEnemyType = new PixelPictureBox();
            lblEnemyHP = new Label();
            hpEnemy = new ProgressBar();
            lblEnemyName = new Label();
            panel1 = new Panel();
            btnSwap = new Button();
            btnFourthAttack = new Button();
            label1 = new Label();
            btnThirdAttack = new Button();
            btnSecondAttack = new Button();
            btnFirstAttack = new Button();
            rtxtDialogue = new RichTextBox();
            gradientPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)weatherBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).BeginInit();
            panelPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPlayerType).BeginInit();
            gradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).BeginInit();
            panelEnemy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // gradientPanel2
            // 
            gradientPanel2.ColorBottom = Color.FromArgb(160, 90, 48);
            gradientPanel2.ColorTop = Color.FromArgb(196, 122, 74);
            gradientPanel2.Controls.Add(weatherBox);
            gradientPanel2.Controls.Add(StartBtn);
            gradientPanel2.Controls.Add(picOwnSprite);
            gradientPanel2.Controls.Add(panelPlayer);
            gradientPanel2.Location = new Point(1, 219);
            gradientPanel2.Name = "gradientPanel2";
            gradientPanel2.Size = new Size(898, 164);
            gradientPanel2.TabIndex = 7;
            // 
            // weatherBox
            // 
            weatherBox.Location = new Point(0, -221);
            weatherBox.Name = "weatherBox";
            weatherBox.Size = new Size(898, 385);
            weatherBox.TabIndex = 8;
            weatherBox.TabStop = false;
            weatherBox.Visible = false;
            // 
            // StartBtn
            // 
            StartBtn.Font = new Font("F1 2021 Display Regular 2", 35.9999962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StartBtn.Location = new Point(367, 22);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(213, 135);
            StartBtn.TabIndex = 2;
            StartBtn.Text = "START";
            StartBtn.UseVisualStyleBackColor = true;
            StartBtn.Click += startBtn_Click;
            // 
            // picOwnSprite
            // 
            picOwnSprite.Location = new Point(107, 4);
            picOwnSprite.Name = "picOwnSprite";
            picOwnSprite.Size = new Size(193, 153);
            picOwnSprite.TabIndex = 0;
            picOwnSprite.TabStop = false;
            // 
            // panelPlayer
            // 
            panelPlayer.BackColor = Color.FromArgb(255, 249, 245);
            panelPlayer.ColorBottom = Color.Empty;
            panelPlayer.ColorTop = Color.Empty;
            panelPlayer.Controls.Add(picPlayerType);
            panelPlayer.Controls.Add(lblPlayerHp);
            panelPlayer.Controls.Add(hpPlayer);
            panelPlayer.Controls.Add(lblPlayerName);
            panelPlayer.CornerRadius = 15;
            panelPlayer.Location = new Point(392, 43);
            panelPlayer.Name = "panelPlayer";
            panelPlayer.Size = new Size(353, 80);
            panelPlayer.TabIndex = 1;
            panelPlayer.Paint += panelPlayer_Paint;
            // 
            // picPlayerType
            // 
            picPlayerType.Image = Properties.Resources.Fire;
            picPlayerType.Location = new Point(301, 16);
            picPlayerType.Name = "picPlayerType";
            picPlayerType.Size = new Size(34, 15);
            picPlayerType.TabIndex = 3;
            picPlayerType.TabStop = false;
            // 
            // lblPlayerHp
            // 
            lblPlayerHp.AutoSize = true;
            lblPlayerHp.Location = new Point(281, 60);
            lblPlayerHp.Name = "lblPlayerHp";
            lblPlayerHp.Size = new Size(54, 15);
            lblPlayerHp.TabIndex = 2;
            lblPlayerHp.Text = "100 / 100";
            // 
            // hpPlayer
            // 
            hpPlayer.BackColor = Color.FromArgb(56, 168, 73);
            hpPlayer.ForeColor = SystemColors.ControlLight;
            hpPlayer.Location = new Point(16, 34);
            hpPlayer.Name = "hpPlayer";
            hpPlayer.Size = new Size(319, 23);
            hpPlayer.TabIndex = 0;
            // 
            // lblPlayerName
            // 
            lblPlayerName.AutoSize = true;
            lblPlayerName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlayerName.Location = new Point(16, 10);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(127, 21);
            lblPlayerName.TabIndex = 1;
            lblPlayerName.Text = "NameAndLevel";
            // 
            // gradientPanel1
            // 
            gradientPanel1.ColorBottom = Color.FromArgb(255, 229, 192);
            gradientPanel1.ColorTop = Color.FromArgb(253, 181, 160);
            gradientPanel1.Controls.Add(ownBallSprite);
            gradientPanel1.Controls.Add(enemyBallSprite);
            gradientPanel1.Controls.Add(picEnemySprite);
            gradientPanel1.Controls.Add(panelEnemy);
            gradientPanel1.Location = new Point(1, -2);
            gradientPanel1.Name = "gradientPanel1";
            gradientPanel1.Size = new Size(898, 225);
            gradientPanel1.TabIndex = 6;
            gradientPanel1.Paint += gradientPanel1_Paint;
            // 
            // ownBallSprite
            // 
            ownBallSprite.Location = new Point(26, 197);
            ownBallSprite.Name = "ownBallSprite";
            ownBallSprite.Size = new Size(24, 25);
            ownBallSprite.TabIndex = 6;
            ownBallSprite.TabStop = false;
            // 
            // enemyBallSprite
            // 
            enemyBallSprite.Location = new Point(832, 29);
            enemyBallSprite.Name = "enemyBallSprite";
            enemyBallSprite.Size = new Size(24, 25);
            enemyBallSprite.TabIndex = 5;
            enemyBallSprite.TabStop = false;
            // 
            // picEnemySprite
            // 
            picEnemySprite.Location = new Point(598, 55);
            picEnemySprite.Name = "picEnemySprite";
            picEnemySprite.Size = new Size(193, 153);
            picEnemySprite.TabIndex = 2;
            picEnemySprite.TabStop = false;
            // 
            // panelEnemy
            // 
            panelEnemy.BackColor = Color.FromArgb(255, 249, 245);
            panelEnemy.ColorBottom = Color.Empty;
            panelEnemy.ColorTop = Color.Empty;
            panelEnemy.Controls.Add(picEnemyType);
            panelEnemy.Controls.Add(lblEnemyHP);
            panelEnemy.Controls.Add(hpEnemy);
            panelEnemy.Controls.Add(lblEnemyName);
            panelEnemy.CornerRadius = 15;
            panelEnemy.Location = new Point(171, 39);
            panelEnemy.Name = "panelEnemy";
            panelEnemy.Size = new Size(353, 80);
            panelEnemy.TabIndex = 4;
            // 
            // picEnemyType
            // 
            picEnemyType.Image = Properties.Resources.Dark;
            picEnemyType.Location = new Point(301, 16);
            picEnemyType.Name = "picEnemyType";
            picEnemyType.Size = new Size(34, 15);
            picEnemyType.TabIndex = 3;
            picEnemyType.TabStop = false;
            // 
            // lblEnemyHP
            // 
            lblEnemyHP.AutoSize = true;
            lblEnemyHP.Location = new Point(281, 60);
            lblEnemyHP.Name = "lblEnemyHP";
            lblEnemyHP.Size = new Size(54, 15);
            lblEnemyHP.TabIndex = 2;
            lblEnemyHP.Text = "100 / 100";
            // 
            // hpEnemy
            // 
            hpEnemy.BackColor = Color.FromArgb(56, 168, 73);
            hpEnemy.ForeColor = SystemColors.ControlLight;
            hpEnemy.Location = new Point(16, 34);
            hpEnemy.Name = "hpEnemy";
            hpEnemy.Size = new Size(319, 23);
            hpEnemy.TabIndex = 0;
            // 
            // lblEnemyName
            // 
            lblEnemyName.AutoSize = true;
            lblEnemyName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnemyName.Location = new Point(16, 10);
            lblEnemyName.Name = "lblEnemyName";
            lblEnemyName.Size = new Size(127, 21);
            lblEnemyName.TabIndex = 1;
            lblEnemyName.Text = "NameAndLevel";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(32, 43, 62);
            panel1.Controls.Add(btnSwap);
            panel1.Controls.Add(btnFourthAttack);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnThirdAttack);
            panel1.Controls.Add(btnSecondAttack);
            panel1.Controls.Add(btnFirstAttack);
            panel1.Controls.Add(rtxtDialogue);
            panel1.Location = new Point(1, 382);
            panel1.Name = "panel1";
            panel1.Size = new Size(898, 299);
            panel1.TabIndex = 5;
            // 
            // btnSwap
            // 
            btnSwap.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSwap.Location = new Point(696, 195);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(191, 44);
            btnSwap.TabIndex = 7;
            btnSwap.Text = "🔁 Swap or Switch";
            btnSwap.UseVisualStyleBackColor = true;
            // 
            // btnFourthAttack
            // 
            btnFourthAttack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFourthAttack.Location = new Point(696, 113);
            btnFourthAttack.Name = "btnFourthAttack";
            btnFourthAttack.Size = new Size(191, 67);
            btnFourthAttack.TabIndex = 4;
            btnFourthAttack.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 249, 245);
            label1.Location = new Point(499, 16);
            label1.Name = "label1";
            label1.Size = new Size(138, 21);
            label1.TabIndex = 1;
            label1.Text = "What will you do?";
            // 
            // btnThirdAttack
            // 
            btnThirdAttack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThirdAttack.Location = new Point(499, 113);
            btnThirdAttack.Name = "btnThirdAttack";
            btnThirdAttack.Size = new Size(191, 67);
            btnThirdAttack.TabIndex = 3;
            btnThirdAttack.UseVisualStyleBackColor = true;
            // 
            // btnSecondAttack
            // 
            btnSecondAttack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSecondAttack.Location = new Point(696, 40);
            btnSecondAttack.Name = "btnSecondAttack";
            btnSecondAttack.Size = new Size(191, 67);
            btnSecondAttack.TabIndex = 2;
            btnSecondAttack.UseVisualStyleBackColor = true;
            // 
            // btnFirstAttack
            // 
            btnFirstAttack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFirstAttack.Location = new Point(499, 40);
            btnFirstAttack.Name = "btnFirstAttack";
            btnFirstAttack.Size = new Size(191, 67);
            btnFirstAttack.TabIndex = 1;
            btnFirstAttack.UseVisualStyleBackColor = true;
            btnFirstAttack.Click += btnFirstAttack_Click;
            // 
            // rtxtDialogue
            // 
            rtxtDialogue.BackColor = Color.FromArgb(11, 15, 19);
            rtxtDialogue.BorderStyle = BorderStyle.None;
            rtxtDialogue.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtxtDialogue.ForeColor = Color.FromArgb(245, 215, 122);
            rtxtDialogue.Location = new Point(11, 16);
            rtxtDialogue.Name = "rtxtDialogue";
            rtxtDialogue.Size = new Size(471, 268);
            rtxtDialogue.TabIndex = 1;
            rtxtDialogue.Text = " Dialogue box goes here";
            // 
            // HostBattle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 679);
            Controls.Add(gradientPanel2);
            Controls.Add(gradientPanel1);
            Controls.Add(panel1);
            Name = "HostBattle";
            Text = "HostBattle";
            gradientPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)weatherBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).EndInit();
            panelPlayer.ResumeLayout(false);
            panelPlayer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPlayerType).EndInit();
            gradientPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).EndInit();
            panelEnemy.ResumeLayout(false);
            panelEnemy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GradientPanel gradientPanel2;
        private GradientPanel gradientPanel1;
        private GradientPanel panelEnemy;
        private PixelPictureBox picEnemyType;
        private Label lblEnemyHP;
        private ProgressBar hpEnemy;
        private Label lblEnemyName;
        private GradientPanel panelPlayer;
        private PixelPictureBox picPlayerType;
        private Label lblPlayerHp;
        private ProgressBar hpPlayer;
        private Label lblPlayerName;
        private Panel panel1;
        private Button btnSwap;
        private Button btnFourthAttack;
        private Label label1;
        private Button btnThirdAttack;
        private Button btnSecondAttack;
        private Button btnFirstAttack;
        private RichTextBox rtxtDialogue;
        private PictureBox picOwnSprite;
        private PictureBox picEnemySprite;
        private Button StartBtn;
        private PictureBox enemyBallSprite;
        private PictureBox ownBallSprite;
        private PictureBox weatherBox;
    }
}