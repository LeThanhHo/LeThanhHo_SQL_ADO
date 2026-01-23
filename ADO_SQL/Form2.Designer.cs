namespace ADO_SQL
{
    partial class Form2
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
            dgvCustomer = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            btNew = new Button();
            btDelete = new Button();
            btEdit = new Button();
            btExit = new Button();
            label1 = new Label();
            label2 = new Label();
            tbId = new TextBox();
            tbName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.AllowUserToDeleteRows = false;
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Columns.AddRange(new DataGridViewColumn[] { id, name });
            dgvCustomer.Location = new Point(22, 24);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomer.Size = new Size(753, 146);
            dgvCustomer.TabIndex = 0;
            dgvCustomer.RowEnter += dgvCustomer_RowEnter;
            // 
            // id
            // 
            id.HeaderText = "MÃ";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.ReadOnly = true;
            // 
            // name
            // 
            name.HeaderText = "TÊN";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // btNew
            // 
            btNew.Location = new Point(183, 359);
            btNew.Name = "btNew";
            btNew.Size = new Size(133, 29);
            btNew.TabIndex = 2;
            btNew.Text = "Thêm";
            btNew.UseVisualStyleBackColor = true;
            btNew.Click += btNew_Click;
            // 
            // btDelete
            // 
            btDelete.Location = new Point(335, 359);
            btDelete.Name = "btDelete";
            btDelete.Size = new Size(133, 29);
            btDelete.TabIndex = 3;
            btDelete.Text = "Xóa";
            btDelete.UseVisualStyleBackColor = true;
            btDelete.Click += btDelete_Click;
            // 
            // btEdit
            // 
            btEdit.Location = new Point(499, 359);
            btEdit.Name = "btEdit";
            btEdit.Size = new Size(133, 29);
            btEdit.TabIndex = 4;
            btEdit.Text = "Sửa";
            btEdit.UseVisualStyleBackColor = true;
            btEdit.Click += btEdit_Click;
            // 
            // btExit
            // 
            btExit.Location = new Point(655, 359);
            btExit.Name = "btExit";
            btExit.Size = new Size(133, 28);
            btExit.TabIndex = 5;
            btExit.Text = "Thoát";
            btExit.UseVisualStyleBackColor = true;
            btExit.Click += btExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 227);
            label1.Name = "label1";
            label1.Size = new Size(32, 20);
            label1.TabIndex = 6;
            label1.Text = "MÃ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 281);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 7;
            label2.Text = "TÊN";
            // 
            // tbId
            // 
            tbId.Location = new Point(107, 224);
            tbId.Name = "tbId";
            tbId.Size = new Size(228, 27);
            tbId.TabIndex = 8;
            // 
            // tbName
            // 
            tbName.Location = new Point(105, 276);
            tbName.Name = "tbName";
            tbName.Size = new Size(401, 27);
            tbName.TabIndex = 9;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tbName);
            Controls.Add(tbId);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btExit);
            Controls.Add(btEdit);
            Controls.Add(btDelete);
            Controls.Add(btNew);
            Controls.Add(dgvCustomer);
            Name = "Form2";
            Text = "Form1";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomer;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn name;
        private Button btNew;
        private Button btDelete;
        private Button btEdit;
        private Button btExit;
        private Label label1;
        private Label label2;
        private TextBox tbId;
        private TextBox tbName;
    }
}
