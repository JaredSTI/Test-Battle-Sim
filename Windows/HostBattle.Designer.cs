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
            weatherBox = new PictureBox();
            StartBtn = new Button();
            picOwnSprite = new Test.Animation.SeeThroughPictureBox();
            panelPlayer = new GradientPanel();
            picOwnType = new PixelPictureBox();
            picOwnType2 = new PixelPictureBox();
            lblPlayerHp = new Label();
            hpPlayer = new ProgressBar();
            lblPlayerName = new Label();
            ownBallSprite = new Test.Animation.SeeThroughPictureBox();
            enemyBallSprite = new Test.Animation.SeeThroughPictureBox();
            picEnemySprite = new Test.Animation.SeeThroughPictureBox();
            panelEnemy = new GradientPanel();
            picEnemyType = new PixelPictureBox();
            picEnemyType2 = new PixelPictureBox();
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
            bgBattlefield = new PictureBox();
            ownStatChange = new PictureBox();
            enemyStatChange = new PictureBox();
            enemyActiveAbility = new GradientPanel();
            label3 = new Label();
            ownActiveAbility = new GradientPanel();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)weatherBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).BeginInit();
            panelPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOwnType).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOwnType2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).BeginInit();
            panelEnemy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyType2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bgBattlefield).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ownStatChange).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemyStatChange).BeginInit();
            enemyActiveAbility.SuspendLayout();
            ownActiveAbility.SuspendLayout();
            SuspendLayout();
            // 
            // weatherBox
            // 
            weatherBox.Location = new Point(0, 0);
            weatherBox.Name = "weatherBox";
            weatherBox.Size = new Size(898, 385);
            weatherBox.TabIndex = 8;
            weatherBox.TabStop = false;
            weatherBox.Visible = false;
            // 
            // StartBtn
            // 
            StartBtn.Font = new Font("F1 2021 Display Regular 2", 35.9999962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StartBtn.Location = new Point(367, 229);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(213, 135);
            StartBtn.TabIndex = 2;
            StartBtn.Text = "START";
            StartBtn.UseVisualStyleBackColor = true;
            StartBtn.Click += startBtn_Click;
            // 
            // picOwnSprite
            // 
            picOwnSprite.BackColor = Color.Transparent;
            picOwnSprite.Location = new Point(117, 197);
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
            panelPlayer.Controls.Add(picOwnType);
            panelPlayer.Controls.Add(picOwnType2);
            panelPlayer.Controls.Add(lblPlayerHp);
            panelPlayer.Controls.Add(hpPlayer);
            panelPlayer.Controls.Add(lblPlayerName);
            panelPlayer.CornerRadius = 15;
            panelPlayer.Location = new Point(437, 245);
            panelPlayer.Name = "panelPlayer";
            panelPlayer.Size = new Size(353, 80);
            panelPlayer.TabIndex = 1;
            panelPlayer.Paint += panelPlayer_Paint;
            // 
            // picOwnType
            // 
            picOwnType.Image = Properties.Resources.Fire;
            picOwnType.Location = new Point(261, 16);
            picOwnType.Name = "picOwnType";
            picOwnType.Size = new Size(34, 15);
            picOwnType.TabIndex = 4;
            picOwnType.TabStop = false;
            // 
            // picOwnType2
            // 
            picOwnType2.Image = Properties.Resources.Fire;
            picOwnType2.Location = new Point(301, 16);
            picOwnType2.Name = "picOwnType2";
            picOwnType2.Size = new Size(34, 15);
            picOwnType2.TabIndex = 3;
            picOwnType2.TabStop = false;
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
            // ownBallSprite
            // 
            ownBallSprite.BackColor = Color.Transparent;
            ownBallSprite.Location = new Point(26, 197);
            ownBallSprite.Name = "ownBallSprite";
            ownBallSprite.Size = new Size(24, 25);
            ownBallSprite.TabIndex = 6;
            ownBallSprite.TabStop = false;
            // 
            // enemyBallSprite
            // 
            enemyBallSprite.BackColor = Color.Transparent;
            enemyBallSprite.Location = new Point(832, 29);
            enemyBallSprite.Name = "enemyBallSprite";
            enemyBallSprite.Size = new Size(24, 25);
            enemyBallSprite.TabIndex = 5;
            enemyBallSprite.TabStop = false;
            // 
            // picEnemySprite
            // 
            picEnemySprite.BackColor = Color.Transparent;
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
            panelEnemy.Controls.Add(picEnemyType2);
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
            picEnemyType.Location = new Point(261, 16);
            picEnemyType.Name = "picEnemyType";
            picEnemyType.Size = new Size(34, 15);
            picEnemyType.TabIndex = 4;
            picEnemyType.TabStop = false;
            // 
            // picEnemyType2
            // 
            picEnemyType2.Image = Properties.Resources.Dark;
            picEnemyType2.Location = new Point(301, 16);
            picEnemyType2.Name = "picEnemyType2";
            picEnemyType2.Size = new Size(34, 15);
            picEnemyType2.TabIndex = 3;
            picEnemyType2.TabStop = false;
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
            // bgBattlefield
            // 
            bgBattlefield.Location = new Point(1, 0);
            bgBattlefield.Name = "bgBattlefield";
            bgBattlefield.Size = new Size(898, 385);
            bgBattlefield.TabIndex = 9;
            bgBattlefield.TabStop = false;
            bgBattlefield.Visible = false;
            // 
            // ownStatChange
            // 
            ownStatChange.Location = new Point(316, 257);
            ownStatChange.Name = "ownStatChange";
            ownStatChange.Size = new Size(90, 93);
            ownStatChange.TabIndex = 11;
            ownStatChange.TabStop = false;
            // 
            // enemyStatChange
            // 
            enemyStatChange.Location = new Point(502, 115);
            enemyStatChange.Name = "enemyStatChange";
            enemyStatChange.Size = new Size(90, 93);
            enemyStatChange.TabIndex = 12;
            enemyStatChange.TabStop = false;
            // 
            // enemyActiveAbility
            // 
            enemyActiveAbility.BackColor = Color.FromArgb(255, 249, 245);
            enemyActiveAbility.ColorBottom = Color.Empty;
            enemyActiveAbility.ColorTop = Color.Empty;
            enemyActiveAbility.Controls.Add(label3);
            enemyActiveAbility.CornerRadius = 15;
            enemyActiveAbility.Location = new Point(545, 172);
            enemyActiveAbility.Name = "enemyActiveAbility";
            enemyActiveAbility.Size = new Size(353, 80);
            enemyActiveAbility.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(121, 31);
            label3.Name = "label3";
            label3.Size = new Size(109, 21);
            label3.TabIndex = 1;
            label3.Text = "ActiveAbility";
            // 
            // ownActiveAbility
            // 
            ownActiveAbility.BackColor = Color.FromArgb(255, 249, 245);
            ownActiveAbility.ColorBottom = Color.Empty;
            ownActiveAbility.ColorTop = Color.Empty;
            ownActiveAbility.Controls.Add(label2);
            ownActiveAbility.CornerRadius = 15;
            ownActiveAbility.Location = new Point(0, 115);
            ownActiveAbility.Name = "ownActiveAbility";
            ownActiveAbility.Size = new Size(353, 80);
            ownActiveAbility.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(121, 31);
            label2.Name = "label2";
            label2.Size = new Size(109, 21);
            label2.TabIndex = 1;
            label2.Text = "ActiveAbility";
            // 
            // HostBattle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 679);
            Controls.Add(StartBtn);
            Controls.Add(enemyStatChange);
            Controls.Add(ownStatChange);
            Controls.Add(ownActiveAbility);
            Controls.Add(enemyActiveAbility);
            Controls.Add(panelEnemy);
            Controls.Add(picEnemySprite);
            Controls.Add(enemyBallSprite);
            Controls.Add(ownBallSprite);
            Controls.Add(panelPlayer);
            Controls.Add(picOwnSprite);
            Controls.Add(weatherBox);
            Controls.Add(panel1);
            Controls.Add(bgBattlefield);
            Name = "HostBattle";
            Text = "HostBattle";
            ((System.ComponentModel.ISupportInitialize)weatherBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).EndInit();
            panelPlayer.ResumeLayout(false);
            panelPlayer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picOwnType).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOwnType2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).EndInit();
            panelEnemy.ResumeLayout(false);
            panelEnemy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyType2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bgBattlefield).EndInit();
            ((System.ComponentModel.ISupportInitialize)ownStatChange).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemyStatChange).EndInit();
            enemyActiveAbility.ResumeLayout(false);
            enemyActiveAbility.PerformLayout();
            ownActiveAbility.ResumeLayout(false);
            ownActiveAbility.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GradientPanel panelEnemy;
        private PixelPictureBox picEnemyType2;
        private Label lblEnemyHP;
        private ProgressBar hpEnemy;
        private Label lblEnemyName;
        private GradientPanel panelPlayer;
        private PixelPictureBox picOwnType2;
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
        private Test.Animation.SeeThroughPictureBox picOwnSprite;
        private Test.Animation.SeeThroughPictureBox picEnemySprite;
        private Button StartBtn;
        private Test.Animation.SeeThroughPictureBox enemyBallSprite;
        private Test.Animation.SeeThroughPictureBox ownBallSprite;
        private PictureBox weatherBox;
        private PictureBox bgBattlefield;
        private PictureBox ownStatChange;
        private PictureBox enemyStatChange;
        private PixelPictureBox picOwnType;
        private PixelPictureBox picEnemyType;
        private GradientPanel enemyActiveAbility;
        private Label label3;
        private GradientPanel ownActiveAbility;
        private Label label2;
    }
}