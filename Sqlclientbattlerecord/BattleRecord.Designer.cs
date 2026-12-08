namespace Test.Sqlclientbattlerecord
{
    partial class BattleRecord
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
            dataGridView1 = new DataGridView();
            addRecordbtn = new Button();
            deleteRecordbtn = new Button();
            modifyExistingRecordbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(25, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(796, 421);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // addRecordbtn
            // 
            addRecordbtn.BackColor = SystemColors.ControlLightLight;
            addRecordbtn.FlatAppearance.BorderColor = Color.Black;
            addRecordbtn.FlatAppearance.BorderSize = 2;
            addRecordbtn.FlatStyle = FlatStyle.Flat;
            addRecordbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addRecordbtn.Location = new Point(185, 484);
            addRecordbtn.Name = "addRecordbtn";
            addRecordbtn.Size = new Size(139, 71);
            addRecordbtn.TabIndex = 8;
            addRecordbtn.Text = "Add Record";
            addRecordbtn.UseVisualStyleBackColor = false;
            // 
            // deleteRecordbtn
            // 
            deleteRecordbtn.BackColor = SystemColors.ControlLightLight;
            deleteRecordbtn.FlatAppearance.BorderColor = Color.Black;
            deleteRecordbtn.FlatAppearance.BorderSize = 2;
            deleteRecordbtn.FlatStyle = FlatStyle.Flat;
            deleteRecordbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteRecordbtn.Location = new Point(355, 484);
            deleteRecordbtn.Name = "deleteRecordbtn";
            deleteRecordbtn.Size = new Size(139, 71);
            deleteRecordbtn.TabIndex = 9;
            deleteRecordbtn.Text = "Delete Record";
            deleteRecordbtn.UseVisualStyleBackColor = false;
            // 
            // modifyExistingRecordbtn
            // 
            modifyExistingRecordbtn.BackColor = SystemColors.ControlLightLight;
            modifyExistingRecordbtn.FlatAppearance.BorderColor = Color.Black;
            modifyExistingRecordbtn.FlatAppearance.BorderSize = 2;
            modifyExistingRecordbtn.FlatStyle = FlatStyle.Flat;
            modifyExistingRecordbtn.Font = new Font("F1 2021 Display Regular 2", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            modifyExistingRecordbtn.Location = new Point(522, 484);
            modifyExistingRecordbtn.Name = "modifyExistingRecordbtn";
            modifyExistingRecordbtn.Size = new Size(139, 71);
            modifyExistingRecordbtn.TabIndex = 10;
            modifyExistingRecordbtn.Text = "Modify Existing";
            modifyExistingRecordbtn.UseVisualStyleBackColor = false;
            // 
            // BattleRecord
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 589);
            Controls.Add(modifyExistingRecordbtn);
            Controls.Add(deleteRecordbtn);
            Controls.Add(addRecordbtn);
            Controls.Add(dataGridView1);
            Name = "BattleRecord";
            Text = "battleRecord";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button addRecordbtn;
        private Button deleteRecordbtn;
        private Button modifyExistingRecordbtn;
    }
}