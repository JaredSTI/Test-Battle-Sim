namespace Test.Windows
{
    partial class ClientBattle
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
            panel1 = new Panel();
            btnSwap = new Button();
            btnFourthAttack = new Button();
            label1 = new Label();
            btnThirdAttack = new Button();
            btnSecondAttack = new Button();
            btnFirstAttack = new Button();
            rtxtDialogue = new RichTextBox();
            weatherBox = new PictureBox();
            ownBallSprite = new Test.Animation.SeeThroughPictureBox();
            enemyBallSprite = new Test.Animation.SeeThroughPictureBox();
            picEnemySprite = new Test.Animation.SeeThroughPictureBox();
            panelEnemy = new GradientPanel();
            picEnemyType2 = new PixelPictureBox();
            picEnemyType = new PixelPictureBox();
            lblEnemyHP = new Label();
            hpEnemy = new ProgressBar();
            lblEnemyName = new Label();
            panelPlayer = new GradientPanel();
            picOwnType = new PixelPictureBox();
            picOwnType2 = new PixelPictureBox();
            lblPlayerHp = new Label();
            hpPlayer = new ProgressBar();
            lblPlayerName = new Label();
            picOwnSprite = new Test.Animation.SeeThroughPictureBox();
            bgBattlefield = new PictureBox();
            enemyStatChange = new PictureBox();
            ownStatChange = new PictureBox();
            ownActiveAbility = new GradientPanel();
            label2 = new Label();
            enemyActiveAbility = new GradientPanel();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)weatherBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).BeginInit();
            panelEnemy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).BeginInit();
            panelPlayer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOwnType).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOwnType2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bgBattlefield).BeginInit();
            ((System.ComponentModel.ISupportInitialize)enemyStatChange).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ownStatChange).BeginInit();
            ownActiveAbility.SuspendLayout();
            enemyActiveAbility.SuspendLayout();
            SuspendLayout();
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
            panel1.Location = new Point(1, 383);
            panel1.Name = "panel1";
            panel1.Size = new Size(898, 299);
            panel1.TabIndex = 0;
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
            // weatherBox
            // 
            weatherBox.Location = new Point(0, 0);
            weatherBox.Name = "weatherBox";
            weatherBox.Size = new Size(898, 385);
            weatherBox.TabIndex = 5;
            weatherBox.TabStop = false;
            weatherBox.Visible = false;
            weatherBox.Click += pictureBox1_Click;
            // 
            // ownBallSprite
            // 
            ownBallSprite.BackColor = Color.Transparent;
            ownBallSprite.Location = new Point(26, 196);
            ownBallSprite.Name = "ownBallSprite";
            ownBallSprite.Size = new Size(24, 25);
            ownBallSprite.TabIndex = 7;
            ownBallSprite.TabStop = false;
            // 
            // enemyBallSprite
            // 
            enemyBallSprite.BackColor = Color.Transparent;
            enemyBallSprite.Location = new Point(832, 28);
            enemyBallSprite.Name = "enemyBallSprite";
            enemyBallSprite.Size = new Size(24, 25);
            enemyBallSprite.TabIndex = 6;
            enemyBallSprite.TabStop = false;
            // 
            // picEnemySprite
            // 
            picEnemySprite.BackColor = Color.Transparent;
            picEnemySprite.Location = new Point(598, 55);
            picEnemySprite.Name = "picEnemySprite";
            picEnemySprite.Size = new Size(193, 153);
            picEnemySprite.TabIndex = 5;
            picEnemySprite.TabStop = false;
            // 
            // panelEnemy
            // 
            panelEnemy.BackColor = Color.FromArgb(255, 249, 245);
            panelEnemy.ColorBottom = Color.Empty;
            panelEnemy.ColorTop = Color.Empty;
            panelEnemy.Controls.Add(picEnemyType2);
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
            // picEnemyType2
            // 
            picEnemyType2.Image = Properties.Resources.Dark;
            picEnemyType2.Location = new Point(301, 16);
            picEnemyType2.Name = "picEnemyType2";
            picEnemyType2.Size = new Size(34, 15);
            picEnemyType2.TabIndex = 3;
            picEnemyType2.TabStop = false;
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
            panelPlayer.Location = new Point(438, 246);
            panelPlayer.Name = "panelPlayer";
            panelPlayer.Size = new Size(353, 80);
            panelPlayer.TabIndex = 1;
            // 
            // picOwnType
            // 
            picOwnType.Image = Properties.Resources.Fire;
            picOwnType.Location = new Point(261, 16);
            picOwnType.Name = "picOwnType";
            picOwnType.Size = new Size(34, 15);
            picOwnType.TabIndex = 3;
            picOwnType.TabStop = false;
            // 
            // picOwnType2
            // 
            picOwnType2.Image = Properties.Resources.Fire;
            picOwnType2.Location = new Point(301, 16);
            picOwnType2.Name = "picOwnType2";
            picOwnType2.Size = new Size(34, 15);
            picOwnType2.TabIndex = 4;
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
            hpPlayer.ForeColor = SystemColors.ControlLightLight;
            hpPlayer.Location = new Point(16, 34);
            hpPlayer.Name = "hpPlayer";
            hpPlayer.Size = new Size(319, 23);
            hpPlayer.TabIndex = 0;
            hpPlayer.Value = 100;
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
            // picOwnSprite
            // 
            picOwnSprite.BackColor = Color.Transparent;
            picOwnSprite.Location = new Point(121, 196);
            picOwnSprite.Name = "picOwnSprite";
            picOwnSprite.Size = new Size(193, 153);
            picOwnSprite.TabIndex = 4;
            picOwnSprite.TabStop = false;
            // 
            // bgBattlefield
            // 
            bgBattlefield.Location = new Point(1, 0);
            bgBattlefield.Name = "bgBattlefield";
            bgBattlefield.Size = new Size(898, 385);
            bgBattlefield.TabIndex = 8;
            bgBattlefield.TabStop = false;
            bgBattlefield.Visible = false;
            // 
            // enemyStatChange
            // 
            enemyStatChange.Location = new Point(502, 115);
            enemyStatChange.Name = "enemyStatChange";
            enemyStatChange.Size = new Size(90, 93);
            enemyStatChange.TabIndex = 9;
            enemyStatChange.TabStop = false;
            // 
            // ownStatChange
            // 
            ownStatChange.Location = new Point(320, 256);
            ownStatChange.Name = "ownStatChange";
            ownStatChange.Size = new Size(90, 93);
            ownStatChange.TabIndex = 10;
            ownStatChange.TabStop = false;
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
            ownActiveAbility.TabIndex = 15;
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
            // enemyActiveAbility
            // 
            enemyActiveAbility.BackColor = Color.FromArgb(255, 249, 245);
            enemyActiveAbility.ColorBottom = Color.Empty;
            enemyActiveAbility.ColorTop = Color.Empty;
            enemyActiveAbility.Controls.Add(label3);
            enemyActiveAbility.CornerRadius = 15;
            enemyActiveAbility.ForeColor = SystemColors.ControlText;
            enemyActiveAbility.Location = new Point(546, 173);
            enemyActiveAbility.Name = "enemyActiveAbility";
            enemyActiveAbility.Size = new Size(353, 80);
            enemyActiveAbility.TabIndex = 16;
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
            // ClientBattle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(900, 679);
            Controls.Add(ownStatChange);
            Controls.Add(enemyStatChange);
            Controls.Add(enemyActiveAbility);
            Controls.Add(ownActiveAbility);
            Controls.Add(panelEnemy);
            Controls.Add(picEnemySprite);
            Controls.Add(enemyBallSprite);
            Controls.Add(ownBallSprite);
            Controls.Add(picOwnSprite);
            Controls.Add(panelPlayer);
            Controls.Add(weatherBox);
            Controls.Add(panel1);
            Controls.Add(bgBattlefield);
            Name = "ClientBattle";
            Text = "ClientBattle";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)weatherBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)ownBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemyBallSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemySprite).EndInit();
            panelEnemy.ResumeLayout(false);
            panelEnemy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEnemyType2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemyType).EndInit();
            panelPlayer.ResumeLayout(false);
            panelPlayer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picOwnType).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOwnType2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOwnSprite).EndInit();
            ((System.ComponentModel.ISupportInitialize)bgBattlefield).EndInit();
            ((System.ComponentModel.ISupportInitialize)enemyStatChange).EndInit();
            ((System.ComponentModel.ISupportInitialize)ownStatChange).EndInit();
            ownActiveAbility.ResumeLayout(false);
            ownActiveAbility.PerformLayout();
            enemyActiveAbility.ResumeLayout(false);
            enemyActiveAbility.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private RichTextBox rtxtDialogue;
        private Button btnFourthAttack;
        private Button btnThirdAttack;
        private Button btnSecondAttack;
        private Button btnFirstAttack;
        private Button btnSwap;
        private GradientPanel panelEnemy;
        private PixelPictureBox picEnemyType2;
        private Label lblEnemyHP;
        private ProgressBar hpEnemy;
        private Label lblEnemyName;
        private Test.Animation.SeeThroughPictureBox picEnemySprite;
        private Test.Animation.SeeThroughPictureBox enemyBallSprite;
        private Test.Animation.SeeThroughPictureBox ownBallSprite;
        private PictureBox weatherBox;
        private GradientPanel panelPlayer;
        private PixelPictureBox picOwnType;
        private Label lblPlayerHp;
        private ProgressBar hpPlayer;
        private Label lblPlayerName;
        private Test.Animation.SeeThroughPictureBox picOwnSprite;
        private PictureBox bgBattlefield;
        private PictureBox enemyStatChange;
        private PictureBox ownStatChange;
        private PixelPictureBox picOwnType2;
        private PixelPictureBox picEnemyType;
        private GradientPanel ownActiveAbility;
        private Label label2;
        private GradientPanel enemyActiveAbility;
        private Label label3;
    }
}