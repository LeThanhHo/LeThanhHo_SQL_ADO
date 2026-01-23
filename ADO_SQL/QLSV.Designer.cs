namespace ADO_SQL
{
    partial class QLSV
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgv_QLSV = new DataGridView();
            avata = new DataGridViewTextBoxColumn();
            id = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            class_sv = new DataGridViewTextBoxColumn();
            khoa = new DataGridViewTextBoxColumn();
            date_of_birth = new DataGridViewTextBoxColumn();
            gender = new DataGridViewTextBoxColumn();
            course = new DataGridViewTextBoxColumn();
            lb_name = new Label();
            pictureBox1 = new PictureBox();
            btn_pic = new Button();
            lb_id = new Label();
            lb_class = new Label();
            lb_khoa = new Label();
            lb_date = new Label();
            lb_gender = new Label();
            lb_course = new Label();
            tb_id = new TextBox();
            tb_name = new TextBox();
            tb_class = new TextBox();
            rdo_Nam = new RadioButton();
            rdo_Nu = new RadioButton();
            bnt_Them = new Button();
            bnt_Edit = new Button();
            bnt_Delete = new Button();
            btn_Close = new Button();
            date_sv = new DateTimePicker();
            cb_khoa = new ComboBox();
            tb_course = new TextBox();
            btn_export = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_QLSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgv_QLSV
            // 
            dgv_QLSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_QLSV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgv_QLSV.BackgroundColor = Color.WhiteSmoke;
            dgv_QLSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_QLSV.Columns.AddRange(new DataGridViewColumn[] { avata, id, name, class_sv, khoa, date_of_birth, gender, course });
            dgv_QLSV.Location = new Point(0, 12);
            dgv_QLSV.Name = "dgv_QLSV";
            dgv_QLSV.RowHeadersWidth = 51;
            dgv_QLSV.Size = new Size(1156, 180);
            dgv_QLSV.TabIndex = 0;
            dgv_QLSV.CellClick += dgv_QLSV_CellClick;
            // 
            // avata
            // 
            avata.HeaderText = "Hình ảnh";
            avata.MinimumWidth = 6;
            avata.Name = "avata";
            // 
            // id
            // 
            id.HeaderText = "MSSV";
            id.MinimumWidth = 6;
            id.Name = "id";
            // 
            // name
            // 
            name.HeaderText = "Họ và tên";
            name.MinimumWidth = 6;
            name.Name = "name";
            // 
            // class_sv
            // 
            class_sv.HeaderText = "Lớp";
            class_sv.MinimumWidth = 6;
            class_sv.Name = "class_sv";
            // 
            // khoa
            // 
            khoa.HeaderText = "Khoa";
            khoa.MinimumWidth = 6;
            khoa.Name = "khoa";
            // 
            // date_of_birth
            // 
            date_of_birth.HeaderText = "Ngày sinh";
            date_of_birth.MinimumWidth = 6;
            date_of_birth.Name = "date_of_birth";
            // 
            // gender
            // 
            gender.HeaderText = "Giới tính";
            gender.MinimumWidth = 6;
            gender.Name = "gender";
            // 
            // course
            // 
            course.HeaderText = "Khóa";
            course.MinimumWidth = 6;
            course.Name = "course";
            // 
            // lb_name
            // 
            lb_name.AutoSize = true;
            lb_name.Location = new Point(180, 255);
            lb_name.Name = "lb_name";
            lb_name.Size = new Size(76, 20);
            lb_name.TabIndex = 34;
            lb_name.Text = "Họ và tên:";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(23, 210);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // btn_pic
            // 
            btn_pic.Location = new Point(23, 380);
            btn_pic.Name = "btn_pic";
            btn_pic.Size = new Size(130, 30);
            btn_pic.TabIndex = 3;
            btn_pic.Text = "Chọn ảnh";
            btn_pic.Click += btn_pic_Click;
            // 
            // lb_id
            // 
            lb_id.AutoSize = true;
            lb_id.Location = new Point(180, 215);
            lb_id.Name = "lb_id";
            lb_id.Size = new Size(50, 20);
            lb_id.TabIndex = 33;
            lb_id.Text = "MSSV:";
            // 
            // lb_class
            // 
            lb_class.AutoSize = true;
            lb_class.Location = new Point(180, 295);
            lb_class.Name = "lb_class";
            lb_class.Size = new Size(37, 20);
            lb_class.TabIndex = 32;
            lb_class.Text = "Lớp:";
            // 
            // lb_khoa
            // 
            lb_khoa.AutoSize = true;
            lb_khoa.Location = new Point(180, 335);
            lb_khoa.Name = "lb_khoa";
            lb_khoa.Size = new Size(46, 20);
            lb_khoa.TabIndex = 31;
            lb_khoa.Text = "Khoa:";
            // 
            // lb_date
            // 
            lb_date.AutoSize = true;
            lb_date.Location = new Point(510, 215);
            lb_date.Name = "lb_date";
            lb_date.Size = new Size(77, 20);
            lb_date.TabIndex = 30;
            lb_date.Text = "Ngày sinh:";
            // 
            // lb_gender
            // 
            lb_gender.AutoSize = true;
            lb_gender.Location = new Point(510, 255);
            lb_gender.Name = "lb_gender";
            lb_gender.Size = new Size(68, 20);
            lb_gender.TabIndex = 29;
            lb_gender.Text = "Giới tính:";
            // 
            // lb_course
            // 
            lb_course.AutoSize = true;
            lb_course.Location = new Point(510, 295);
            lb_course.Name = "lb_course";
            lb_course.Size = new Size(46, 20);
            lb_course.TabIndex = 28;
            lb_course.Text = "Khóa:";
            // 
            // tb_id
            // 
            tb_id.Location = new Point(270, 212);
            tb_id.Name = "tb_id";
            tb_id.Size = new Size(200, 27);
            tb_id.TabIndex = 10;
            // 
            // tb_name
            // 
            tb_name.Location = new Point(270, 252);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(200, 27);
            tb_name.TabIndex = 11;
            // 
            // tb_class
            // 
            tb_class.Location = new Point(270, 292);
            tb_class.Name = "tb_class";
            tb_class.Size = new Size(200, 27);
            tb_class.TabIndex = 12;
            // 
            // rdo_Nam
            // 
            rdo_Nam.AutoSize = true;
            rdo_Nam.Checked = true;
            rdo_Nam.Location = new Point(600, 253);
            rdo_Nam.Name = "rdo_Nam";
            rdo_Nam.Size = new Size(62, 24);
            rdo_Nam.TabIndex = 27;
            rdo_Nam.TabStop = true;
            rdo_Nam.Text = "Nam";
            // 
            // rdo_Nu
            // 
            rdo_Nu.AutoSize = true;
            rdo_Nu.Location = new Point(680, 253);
            rdo_Nu.Name = "rdo_Nu";
            rdo_Nu.Size = new Size(50, 24);
            rdo_Nu.TabIndex = 26;
            rdo_Nu.Text = "Nữ";
            // 
            // bnt_Them
            // 
            bnt_Them.BackColor = Color.LightSkyBlue;
            bnt_Them.Location = new Point(270, 430);
            bnt_Them.Name = "bnt_Them";
            bnt_Them.Size = new Size(100, 35);
            bnt_Them.TabIndex = 25;
            bnt_Them.Text = "Thêm mới";
            bnt_Them.UseVisualStyleBackColor = false;
            bnt_Them.Click += bnt_Them_Click;
            // 
            // bnt_Edit
            // 
            bnt_Edit.BackColor = Color.LightGreen;
            bnt_Edit.Location = new Point(390, 430);
            bnt_Edit.Name = "bnt_Edit";
            bnt_Edit.Size = new Size(100, 35);
            bnt_Edit.TabIndex = 24;
            bnt_Edit.Text = "Cập nhật";
            bnt_Edit.UseVisualStyleBackColor = false;
            bnt_Edit.Click += bnt_Edit_Click;
            // 
            // bnt_Delete
            // 
            bnt_Delete.BackColor = Color.LightCoral;
            bnt_Delete.Location = new Point(510, 430);
            bnt_Delete.Name = "bnt_Delete";
            bnt_Delete.Size = new Size(100, 35);
            bnt_Delete.TabIndex = 23;
            bnt_Delete.Text = "Xóa bỏ";
            bnt_Delete.UseVisualStyleBackColor = false;
            bnt_Delete.Click += bnt_Delete_Click;
            // 
            // btn_Close
            // 
            btn_Close.Location = new Point(630, 430);
            btn_Close.Name = "btn_Close";
            btn_Close.Size = new Size(100, 35);
            btn_Close.TabIndex = 22;
            btn_Close.Text = "Đóng";
            btn_Close.Click += btn_Close_Click;
            // 
            // date_sv
            // 
            date_sv.Location = new Point(600, 212);
            date_sv.Name = "date_sv";
            date_sv.Size = new Size(200, 27);
            date_sv.TabIndex = 21;
            // 
            // cb_khoa
            // 
            cb_khoa.FormattingEnabled = true;
            cb_khoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Cơ khí", "Quản trị kinh doanh", "Du lịch", "Điện, điện tử", "Tài chính ngân hàng" });
            cb_khoa.Location = new Point(270, 335);
            cb_khoa.Name = "cb_khoa";
            cb_khoa.Size = new Size(200, 28);
            cb_khoa.TabIndex = 35;
            // 
            // tb_course
            // 
            tb_course.Location = new Point(600, 292);
            tb_course.Name = "tb_course";
            tb_course.Size = new Size(200, 27);
            tb_course.TabIndex = 0;
            // 
            // btn_export
            // 
            btn_export.Location = new Point(754, 430);
            btn_export.Name = "btn_export";
            btn_export.Size = new Size(100, 35);
            btn_export.TabIndex = 36;
            btn_export.Text = "Xuất excel";
            btn_export.Click += btn_export_Click;
            // 
            // QLSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 500);
            Controls.Add(btn_export);
            Controls.Add(cb_khoa);
            Controls.Add(tb_course);
            Controls.Add(date_sv);
            Controls.Add(btn_Close);
            Controls.Add(bnt_Delete);
            Controls.Add(bnt_Edit);
            Controls.Add(bnt_Them);
            Controls.Add(rdo_Nu);
            Controls.Add(rdo_Nam);
            Controls.Add(tb_class);
            Controls.Add(tb_name);
            Controls.Add(tb_id);
            Controls.Add(lb_course);
            Controls.Add(lb_gender);
            Controls.Add(lb_date);
            Controls.Add(lb_khoa);
            Controls.Add(lb_class);
            Controls.Add(lb_id);
            Controls.Add(btn_pic);
            Controls.Add(pictureBox1);
            Controls.Add(lb_name);
            Controls.Add(dgv_QLSV);
            Name = "QLSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Sinh viên";
            Load += QLSV_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_QLSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        // ... (Giữ nguyên các khai báo private bên dưới)
        private DataGridView dgv_QLSV;
        private DataGridViewTextBoxColumn avata;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn class_sv;
        private DataGridViewTextBoxColumn khoa;
        private DataGridViewTextBoxColumn date_of_birth;
        private DataGridViewTextBoxColumn gender;
        private DataGridViewTextBoxColumn course;
        private Label lb_name;
        private PictureBox pictureBox1;
        private Button btn_pic;
        private Label lb_id;
        private Label lb_class;
        private Label lb_khoa;
        private Label lb_date;
        private Label lb_gender;
        private Label lb_course;
        private TextBox tb_id;
        private TextBox tb_name;
        private TextBox tb_class;
        private RadioButton rdo_Nam;
        private RadioButton rdo_Nu;
        private Button bnt_Them;
        private Button bnt_Edit;
        private Button bnt_Delete;
        private Button btn_Close;
        private DateTimePicker date_sv;
        private ComboBox cb_khoa;
        private TextBox tb_course;
        private Button btn_export;
    }
}