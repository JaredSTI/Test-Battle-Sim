#nullable disable
namespace Test
{
    partial class TeamBuilder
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
            slotsList = new ListBox();
            exportBox = new TextBox();
            editorPanel = new Panel();
            lblSpecies = new Label();
            speciesBox = new ComboBox();
            lblNickname = new Label();
            nickBox = new TextBox();
            lblLevel = new Label();
            levelBox = new NumericUpDown();
            lblAbility = new Label();
            abilityBox = new ComboBox();
            lblItem = new Label();
            itemBox = new ComboBox();
            lblMove1 = new Label();
            move1Box = new ComboBox();
            lblMove2 = new Label();
            move2Box = new ComboBox();
            lblMove3 = new Label();
            move3Box = new ComboBox();
            lblMove4 = new Label();
            move4Box = new ComboBox();
            lblEvs = new Label();
            lblStatHp = new Label();
            evHp = new NumericUpDown();
            lblStatAtk = new Label();
            evAtk = new NumericUpDown();
            lblStatDef = new Label();
            evDef = new NumericUpDown();
            lblStatSpa = new Label();
            evSpa = new NumericUpDown();
            lblStatSpd = new Label();
            evSpd = new NumericUpDown();
            lblStatSpe = new Label();
            evSpe = new NumericUpDown();
            evTotalLabel = new Label();
            clearBtn = new Button();
            editorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)levelBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evAtk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evDef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evSpa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evSpd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)evSpe).BeginInit();
            SuspendLayout();
            // 
            // slotsList
            // 
            slotsList.Dock = DockStyle.Left;
            slotsList.Font = new Font("Segoe UI", 11.25F);
            slotsList.FormattingEnabled = true;
            slotsList.IntegralHeight = false;
            slotsList.Location = new Point(0, 0);
            slotsList.Name = "slotsList";
            slotsList.Size = new Size(170, 560);
            slotsList.TabIndex = 0;
            slotsList.SelectedIndexChanged += slotsList_SelectedIndexChanged;
            // 
            // exportBox
            // 
            exportBox.Dock = DockStyle.Right;
            exportBox.Font = new Font("Consolas", 9.5F);
            exportBox.Location = new Point(690, 0);
            exportBox.Multiline = true;
            exportBox.Name = "exportBox";
            exportBox.ReadOnly = true;
            exportBox.ScrollBars = ScrollBars.Vertical;
            exportBox.Size = new Size(270, 560);
            exportBox.TabIndex = 2;
            // 
            // editorPanel
            // 
            editorPanel.AutoScroll = true;
            editorPanel.Controls.Add(lblSpecies);
            editorPanel.Controls.Add(speciesBox);
            editorPanel.Controls.Add(lblNickname);
            editorPanel.Controls.Add(nickBox);
            editorPanel.Controls.Add(lblLevel);
            editorPanel.Controls.Add(levelBox);
            editorPanel.Controls.Add(lblAbility);
            editorPanel.Controls.Add(abilityBox);
            editorPanel.Controls.Add(lblItem);
            editorPanel.Controls.Add(itemBox);
            editorPanel.Controls.Add(lblMove1);
            editorPanel.Controls.Add(move1Box);
            editorPanel.Controls.Add(lblMove2);
            editorPanel.Controls.Add(move2Box);
            editorPanel.Controls.Add(lblMove3);
            editorPanel.Controls.Add(move3Box);
            editorPanel.Controls.Add(lblMove4);
            editorPanel.Controls.Add(move4Box);
            editorPanel.Controls.Add(lblEvs);
            editorPanel.Controls.Add(lblStatHp);
            editorPanel.Controls.Add(evHp);
            editorPanel.Controls.Add(lblStatAtk);
            editorPanel.Controls.Add(evAtk);
            editorPanel.Controls.Add(lblStatDef);
            editorPanel.Controls.Add(evDef);
            editorPanel.Controls.Add(lblStatSpa);
            editorPanel.Controls.Add(evSpa);
            editorPanel.Controls.Add(lblStatSpd);
            editorPanel.Controls.Add(evSpd);
            editorPanel.Controls.Add(lblStatSpe);
            editorPanel.Controls.Add(evSpe);
            editorPanel.Controls.Add(evTotalLabel);
            editorPanel.Controls.Add(clearBtn);
            editorPanel.Dock = DockStyle.Fill;
            editorPanel.Location = new Point(170, 0);
            editorPanel.Name = "editorPanel";
            editorPanel.Size = new Size(520, 560);
            editorPanel.TabIndex = 1;
            // 
            // lblSpecies
            // 
            lblSpecies.AutoSize = true;
            lblSpecies.Location = new Point(16, 23);
            lblSpecies.Name = "lblSpecies";
            lblSpecies.Size = new Size(66, 19);
            lblSpecies.TabIndex = 0;
            lblSpecies.Text = "Pokémon";
            // 
            // speciesBox
            // 
            speciesBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            speciesBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            speciesBox.Location = new Point(110, 20);
            speciesBox.Name = "speciesBox";
            speciesBox.Size = new Size(220, 25);
            speciesBox.TabIndex = 20;
            speciesBox.SelectedIndexChanged += this.speciesBox_SelectedIndexChanged;
            speciesBox.TextChanged += Field_Changed;
            // 
            // lblNickname
            // 
            lblNickname.AutoSize = true;
            lblNickname.Location = new Point(16, 58);
            lblNickname.Name = "lblNickname";
            lblNickname.Size = new Size(69, 19);
            lblNickname.TabIndex = 1;
            lblNickname.Text = "Nickname";
            // 
            // nickBox
            // 
            nickBox.Location = new Point(110, 55);
            nickBox.Name = "nickBox";
            nickBox.Size = new Size(220, 25);
            nickBox.TabIndex = 21;
            nickBox.TextChanged += Field_Changed;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(16, 93);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(40, 19);
            lblLevel.TabIndex = 2;
            lblLevel.Text = "Level";
            // 
            // levelBox
            // 
            levelBox.Location = new Point(110, 90);
            levelBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            levelBox.Name = "levelBox";
            levelBox.Size = new Size(60, 25);
            levelBox.TabIndex = 22;
            levelBox.Value = new decimal(new int[] { 100, 0, 0, 0 });
            levelBox.ValueChanged += Field_Changed;
            // 
            // lblAbility
            // 
            lblAbility.AutoSize = true;
            lblAbility.Location = new Point(16, 128);
            lblAbility.Name = "lblAbility";
            lblAbility.Size = new Size(47, 19);
            lblAbility.TabIndex = 3;
            lblAbility.Text = "Ability";
            // 
            // abilityBox
            // 
            abilityBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            abilityBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            abilityBox.Location = new Point(110, 125);
            abilityBox.Name = "abilityBox";
            abilityBox.Size = new Size(220, 25);
            abilityBox.TabIndex = 23;
            abilityBox.TextChanged += Field_Changed;
            // 
            // lblItem
            // 
            lblItem.AutoSize = true;
            lblItem.Location = new Point(16, 163);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(37, 19);
            lblItem.TabIndex = 4;
            lblItem.Text = "Item";
            // 
            // itemBox
            // 
            itemBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            itemBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            itemBox.Location = new Point(110, 160);
            itemBox.Name = "itemBox";
            itemBox.Size = new Size(220, 25);
            itemBox.TabIndex = 24;
            itemBox.TextChanged += Field_Changed;
            // 
            // lblMove1
            // 
            lblMove1.AutoSize = true;
            lblMove1.Location = new Point(16, 198);
            lblMove1.Name = "lblMove1";
            lblMove1.Size = new Size(56, 19);
            lblMove1.TabIndex = 5;
            lblMove1.Text = "Move 1";
            // 
            // move1Box
            // 
            move1Box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            move1Box.AutoCompleteSource = AutoCompleteSource.ListItems;
            move1Box.Location = new Point(110, 195);
            move1Box.Name = "move1Box";
            move1Box.Size = new Size(220, 25);
            move1Box.TabIndex = 25;
            move1Box.TextChanged += Field_Changed;
            // 
            // lblMove2
            // 
            lblMove2.AutoSize = true;
            lblMove2.Location = new Point(16, 233);
            lblMove2.Name = "lblMove2";
            lblMove2.Size = new Size(56, 19);
            lblMove2.TabIndex = 6;
            lblMove2.Text = "Move 2";
            // 
            // move2Box
            // 
            move2Box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            move2Box.AutoCompleteSource = AutoCompleteSource.ListItems;
            move2Box.Location = new Point(110, 230);
            move2Box.Name = "move2Box";
            move2Box.Size = new Size(220, 25);
            move2Box.TabIndex = 26;
            move2Box.TextChanged += Field_Changed;
            // 
            // lblMove3
            // 
            lblMove3.AutoSize = true;
            lblMove3.Location = new Point(16, 268);
            lblMove3.Name = "lblMove3";
            lblMove3.Size = new Size(56, 19);
            lblMove3.TabIndex = 7;
            lblMove3.Text = "Move 3";
            // 
            // move3Box
            // 
            move3Box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            move3Box.AutoCompleteSource = AutoCompleteSource.ListItems;
            move3Box.Location = new Point(110, 265);
            move3Box.Name = "move3Box";
            move3Box.Size = new Size(220, 25);
            move3Box.TabIndex = 27;
            move3Box.TextChanged += Field_Changed;
            // 
            // lblMove4
            // 
            lblMove4.AutoSize = true;
            lblMove4.Location = new Point(16, 303);
            lblMove4.Name = "lblMove4";
            lblMove4.Size = new Size(56, 19);
            lblMove4.TabIndex = 8;
            lblMove4.Text = "Move 4";
            // 
            // move4Box
            // 
            move4Box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            move4Box.AutoCompleteSource = AutoCompleteSource.ListItems;
            move4Box.Location = new Point(110, 300);
            move4Box.Name = "move4Box";
            move4Box.Size = new Size(220, 25);
            move4Box.TabIndex = 28;
            move4Box.TextChanged += Field_Changed;
            // 
            // lblEvs
            // 
            lblEvs.AutoSize = true;
            lblEvs.Location = new Point(16, 358);
            lblEvs.Name = "lblEvs";
            lblEvs.Size = new Size(31, 19);
            lblEvs.TabIndex = 9;
            lblEvs.Text = "EVs";
            // 
            // lblStatHp
            // 
            lblStatHp.AutoSize = true;
            lblStatHp.Location = new Point(110, 358);
            lblStatHp.Name = "lblStatHp";
            lblStatHp.Size = new Size(27, 19);
            lblStatHp.TabIndex = 30;
            lblStatHp.Text = "HP";
            // 
            // evHp
            // 
            evHp.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evHp.Location = new Point(110, 380);
            evHp.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evHp.Name = "evHp";
            evHp.Size = new Size(55, 25);
            evHp.TabIndex = 31;
            evHp.ValueChanged += Ev_ValueChanged;
            // 
            // lblStatAtk
            // 
            lblStatAtk.AutoSize = true;
            lblStatAtk.Location = new Point(172, 358);
            lblStatAtk.Name = "lblStatAtk";
            lblStatAtk.Size = new Size(30, 19);
            lblStatAtk.TabIndex = 32;
            lblStatAtk.Text = "Atk";
            // 
            // evAtk
            // 
            evAtk.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evAtk.Location = new Point(172, 380);
            evAtk.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evAtk.Name = "evAtk";
            evAtk.Size = new Size(55, 25);
            evAtk.TabIndex = 33;
            evAtk.ValueChanged += Ev_ValueChanged;
            // 
            // lblStatDef
            // 
            lblStatDef.AutoSize = true;
            lblStatDef.Location = new Point(234, 358);
            lblStatDef.Name = "lblStatDef";
            lblStatDef.Size = new Size(30, 19);
            lblStatDef.TabIndex = 34;
            lblStatDef.Text = "Def";
            // 
            // evDef
            // 
            evDef.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evDef.Location = new Point(234, 380);
            evDef.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evDef.Name = "evDef";
            evDef.Size = new Size(55, 25);
            evDef.TabIndex = 35;
            evDef.ValueChanged += Ev_ValueChanged;
            // 
            // lblStatSpa
            // 
            lblStatSpa.AutoSize = true;
            lblStatSpa.Location = new Point(296, 358);
            lblStatSpa.Name = "lblStatSpa";
            lblStatSpa.Size = new Size(33, 19);
            lblStatSpa.TabIndex = 36;
            lblStatSpa.Text = "SpA";
            // 
            // evSpa
            // 
            evSpa.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evSpa.Location = new Point(296, 380);
            evSpa.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evSpa.Name = "evSpa";
            evSpa.Size = new Size(55, 25);
            evSpa.TabIndex = 37;
            evSpa.ValueChanged += Ev_ValueChanged;
            // 
            // lblStatSpd
            // 
            lblStatSpd.AutoSize = true;
            lblStatSpd.Location = new Point(358, 358);
            lblStatSpd.Name = "lblStatSpd";
            lblStatSpd.Size = new Size(34, 19);
            lblStatSpd.TabIndex = 38;
            lblStatSpd.Text = "SpD";
            // 
            // evSpd
            // 
            evSpd.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evSpd.Location = new Point(358, 380);
            evSpd.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evSpd.Name = "evSpd";
            evSpd.Size = new Size(55, 25);
            evSpd.TabIndex = 39;
            evSpd.ValueChanged += Ev_ValueChanged;
            // 
            // lblStatSpe
            // 
            lblStatSpe.AutoSize = true;
            lblStatSpe.Location = new Point(420, 358);
            lblStatSpe.Name = "lblStatSpe";
            lblStatSpe.Size = new Size(31, 19);
            lblStatSpe.TabIndex = 40;
            lblStatSpe.Text = "Spe";
            // 
            // evSpe
            // 
            evSpe.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            evSpe.Location = new Point(420, 380);
            evSpe.Maximum = new decimal(new int[] { 252, 0, 0, 0 });
            evSpe.Name = "evSpe";
            evSpe.Size = new Size(55, 25);
            evSpe.TabIndex = 41;
            evSpe.ValueChanged += Ev_ValueChanged;
            // 
            // evTotalLabel
            // 
            evTotalLabel.AutoSize = true;
            evTotalLabel.Location = new Point(110, 415);
            evTotalLabel.Name = "evTotalLabel";
            evTotalLabel.Size = new Size(90, 19);
            evTotalLabel.TabIndex = 50;
            evTotalLabel.Text = "Total: 0 / 510";
            // 
            // clearBtn
            // 
            clearBtn.AutoSize = true;
            clearBtn.Location = new Point(110, 450);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(85, 30);
            clearBtn.TabIndex = 51;
            clearBtn.Text = "Clear slot";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // TeamBuilder
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 560);
            Controls.Add(editorPanel);
            Controls.Add(exportBox);
            Controls.Add(slotsList);
            Font = new Font("Segoe UI", 10F);
            Name = "TeamBuilder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Team Builder (example)";
            editorPanel.ResumeLayout(false);
            editorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)levelBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)evHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)evAtk).EndInit();
            ((System.ComponentModel.ISupportInitialize)evDef).EndInit();
            ((System.ComponentModel.ISupportInitialize)evSpa).EndInit();
            ((System.ComponentModel.ISupportInitialize)evSpd).EndInit();
            ((System.ComponentModel.ISupportInitialize)evSpe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox slotsList;
        private TextBox exportBox;
        private Panel editorPanel;
        private Label lblSpecies;
        private Label lblNickname;
        private Label lblLevel;
        private Label lblAbility;
        private Label lblItem;
        private Label lblMove1;
        private Label lblMove2;
        private Label lblMove3;
        private Label lblMove4;
        private Label lblEvs;
        private ComboBox speciesBox;
        private ComboBox abilityBox;
        private ComboBox itemBox;
        private ComboBox move1Box;
        private ComboBox move2Box;
        private ComboBox move3Box;
        private ComboBox move4Box;
        private TextBox nickBox;
        private NumericUpDown levelBox;
        private Label lblStatHp;
        private NumericUpDown evHp;
        private Label lblStatAtk;
        private NumericUpDown evAtk;
        private Label lblStatDef;
        private NumericUpDown evDef;
        private Label lblStatSpa;
        private NumericUpDown evSpa;
        private Label lblStatSpd;
        private NumericUpDown evSpd;
        private Label lblStatSpe;
        private NumericUpDown evSpe;
        private Label evTotalLabel;
        private Button clearBtn;
    }
}
