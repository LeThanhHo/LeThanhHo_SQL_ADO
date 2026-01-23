namespace ADO_SQL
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
            dgvCustomer = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            btRead = new Button();
            btNew = new Button();
            btDelete = new Button();
            btEdit = new Button();
            btExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToDeleteRows = false;
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Columns.AddRange(new DataGridViewColumn[] { id, name });
            dgvCustomer.Location = new Point(22, 24);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.Size = new Size(753, 300);
            dgvCustomer.TabIndex = 0;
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
            // btRead
            // 
            btRead.Location = new Point(31, 359);
            btRead.Name = "btRead";
            btRead.Size = new Size(133, 29);
            btRead.TabIndex = 1;
            btRead.Text = "Đọc dữ liệu";
            btRead.UseVisualStyleBackColor = true;
            btRead.Click += btRead_Click;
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
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btExit);
            Controls.Add(btEdit);
            Controls.Add(btDelete);
            Controls.Add(btNew);
            Controls.Add(btRead);
            Controls.Add(dgvCustomer);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCustomer;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn name;
        private Button btRead;
        private Button btNew;
        private Button btDelete;
        private Button btEdit;
        private Button btExit;
    }
}
