using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.HRMForm
{
    partial class HRM_Infor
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgv = new System.Windows.Forms.DataGridView();
            this.NameTab_Infor = new System.Windows.Forms.Label();
            this.Find_BTN = new System.Windows.Forms.Button();
            this.ExportExcel = new System.Windows.Forms.Button();
            this.Add_Button = new System.Windows.Forms.Button();
            this.More_Infor = new System.Windows.Forms.Panel();
            this.Add_Button_OK = new System.Windows.Forms.Button();
            this.More_BtnDel = new System.Windows.Forms.Button();
            this.More_XemHopDong = new System.Windows.Forms.Button();
            this.More_BtnEditOK = new System.Windows.Forms.Button();
            this.More_BtnEdit = new System.Windows.Forms.Button();
            this.More_NuNV = new System.Windows.Forms.Button();
            this.More_NamNV = new System.Windows.Forms.Button();
            this.More_ChangePic = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.More_HoVaTenNV = new System.Windows.Forms.Label();
            this.More_Out = new System.Windows.Forms.Label();
            this.More_Name = new System.Windows.Forms.Label();
            this.GoTo_Health = new System.Windows.Forms.Button();
            this.More_HopDongNV = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.More_HopDongNV_Thang = new System.Windows.Forms.Label();
            this.More_HopDongNv_Out = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.More_HopDongNV_ChuKi_HoVaTen = new System.Windows.Forms.Label();
            this.More_HopDongNV_ChuKi_Ten = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.dateContract = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.More_HopDongNV_HoVaTen = new System.Windows.Forms.Label();
            this.More_HopDongNV_Nam = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.More_HopDongNV_Ngay = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtWork = new System.Windows.Forms.Label();
            this.work = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.Label();
            this.txtGender = new System.Windows.Forms.Label();
            this.txtDate = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.More_NamSinhNV = new UpPlaceHolderTextBox();
            this.More_PhongBanNV = new LabeledComboBox();
            this.More_CongViecNV = new LabeledComboBox();
            this.More_MaNV = new UpPlaceHolderTextBox();
            this.Find_PhongBan = new FlatComboBox();
            this.Find_Gender = new FlatComboBox();
            this.Find_Name = new PlaceholderTextBox();
            this.Find_CongViec = new FlatComboBox();
            this.More_Pic = new System.Windows.Forms.PictureBox();
            this.More_txtHoVaTenNV = new UpPlaceHolderTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.More_Infor.SuspendLayout();
            this.panel1.SuspendLayout();
            this.More_HopDongNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.More_Pic)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(33, 119);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(865, 432);
            this.dgv.TabIndex = 0;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // NameTab_Infor
            // 
            this.NameTab_Infor.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Infor.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTab_Infor.ForeColor = System.Drawing.Color.Black;
            this.NameTab_Infor.Location = new System.Drawing.Point(25, 11);
            this.NameTab_Infor.Name = "NameTab_Infor";
            this.NameTab_Infor.Size = new System.Drawing.Size(330, 54);
            this.NameTab_Infor.TabIndex = 2;
            this.NameTab_Infor.Text = "Danh sách nhân viên";
            this.NameTab_Infor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Find_BTN
            // 
            this.Find_BTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.Find_BTN.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find_BTN.ForeColor = System.Drawing.Color.White;
            this.Find_BTN.Location = new System.Drawing.Point(786, 80);
            this.Find_BTN.Name = "Find_BTN";
            this.Find_BTN.Size = new System.Drawing.Size(112, 32);
            this.Find_BTN.TabIndex = 8;
            this.Find_BTN.Text = "Tìm";
            this.Find_BTN.UseVisualStyleBackColor = false;
            this.Find_BTN.Click += new System.EventHandler(this.Find_BTN_Click);
            // 
            // ExportExcel
            // 
            this.ExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ExportExcel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExportExcel.ForeColor = System.Drawing.Color.White;
            this.ExportExcel.Location = new System.Drawing.Point(786, 580);
            this.ExportExcel.Name = "ExportExcel";
            this.ExportExcel.Size = new System.Drawing.Size(112, 32);
            this.ExportExcel.TabIndex = 9;
            this.ExportExcel.Text = "Xuất Excel";
            this.ExportExcel.UseVisualStyleBackColor = false;
            this.ExportExcel.Click += new System.EventHandler(this.ExportExcel_Click);
            // 
            // Add_Button
            // 
            this.Add_Button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(152)))), ((int)(((byte)(89)))));
            this.Add_Button.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add_Button.ForeColor = System.Drawing.Color.White;
            this.Add_Button.Location = new System.Drawing.Point(33, 572);
            this.Add_Button.Name = "Add_Button";
            this.Add_Button.Size = new System.Drawing.Size(112, 35);
            this.Add_Button.TabIndex = 10;
            this.Add_Button.Text = "Thêm mới";
            this.Add_Button.UseVisualStyleBackColor = false;
            this.Add_Button.Click += new System.EventHandler(this.Add_Button_Click);
            // 
            // More_Infor
            // 
            this.More_Infor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.More_Infor.Controls.Add(this.Add_Button_OK);
            this.More_Infor.Controls.Add(this.More_BtnDel);
            this.More_Infor.Controls.Add(this.More_XemHopDong);
            this.More_Infor.Controls.Add(this.More_BtnEditOK);
            this.More_Infor.Controls.Add(this.More_BtnEdit);
            this.More_Infor.Controls.Add(this.More_NuNV);
            this.More_Infor.Controls.Add(this.More_NamNV);
            this.More_Infor.Controls.Add(this.More_NamSinhNV);
            this.More_Infor.Controls.Add(this.More_PhongBanNV);
            this.More_Infor.Controls.Add(this.More_CongViecNV);
            this.More_Infor.Controls.Add(this.More_MaNV);
            this.More_Infor.Controls.Add(this.More_ChangePic);
            this.More_Infor.Controls.Add(this.More_Pic);
            this.More_Infor.Controls.Add(this.panel1);
            this.More_Infor.Location = new System.Drawing.Point(160, 160);
            this.More_Infor.Name = "More_Infor";
            this.More_Infor.Size = new System.Drawing.Size(597, 351);
            this.More_Infor.TabIndex = 12;
            // 
            // Add_Button_OK
            // 
            this.Add_Button_OK.BackColor = System.Drawing.Color.DimGray;
            this.Add_Button_OK.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add_Button_OK.ForeColor = System.Drawing.Color.White;
            this.Add_Button_OK.Location = new System.Drawing.Point(477, 281);
            this.Add_Button_OK.Name = "Add_Button_OK";
            this.Add_Button_OK.Size = new System.Drawing.Size(103, 38);
            this.Add_Button_OK.TabIndex = 25;
            this.Add_Button_OK.Text = "OK";
            this.Add_Button_OK.UseVisualStyleBackColor = false;
            this.Add_Button_OK.Click += new System.EventHandler(this.Add_Button_OK_Click);
            // 
            // More_BtnDel
            // 
            this.More_BtnDel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.More_BtnDel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_BtnDel.ForeColor = System.Drawing.Color.White;
            this.More_BtnDel.Location = new System.Drawing.Point(477, 214);
            this.More_BtnDel.Name = "More_BtnDel";
            this.More_BtnDel.Size = new System.Drawing.Size(103, 38);
            this.More_BtnDel.TabIndex = 24;
            this.More_BtnDel.Text = "Xóa";
            this.More_BtnDel.UseVisualStyleBackColor = false;
            this.More_BtnDel.Click += new System.EventHandler(this.More_BtnDel_Click);
            // 
            // More_XemHopDong
            // 
            this.More_XemHopDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.More_XemHopDong.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_XemHopDong.ForeColor = System.Drawing.Color.White;
            this.More_XemHopDong.Location = new System.Drawing.Point(246, 281);
            this.More_XemHopDong.Name = "More_XemHopDong";
            this.More_XemHopDong.Size = new System.Drawing.Size(200, 38);
            this.More_XemHopDong.TabIndex = 23;
            this.More_XemHopDong.Text = "Xem Hợp đồng";
            this.More_XemHopDong.UseVisualStyleBackColor = false;
            this.More_XemHopDong.Click += new System.EventHandler(this.More_XemHopDong_Click);
            // 
            // More_BtnEditOK
            // 
            this.More_BtnEditOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.More_BtnEditOK.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_BtnEditOK.ForeColor = System.Drawing.Color.White;
            this.More_BtnEditOK.Location = new System.Drawing.Point(477, 281);
            this.More_BtnEditOK.Name = "More_BtnEditOK";
            this.More_BtnEditOK.Size = new System.Drawing.Size(103, 38);
            this.More_BtnEditOK.TabIndex = 22;
            this.More_BtnEditOK.Text = "OK";
            this.More_BtnEditOK.UseVisualStyleBackColor = false;
            this.More_BtnEditOK.Click += new System.EventHandler(this.More_BtnEditOK_Click);
            // 
            // More_BtnEdit
            // 
            this.More_BtnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.More_BtnEdit.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_BtnEdit.ForeColor = System.Drawing.Color.White;
            this.More_BtnEdit.Location = new System.Drawing.Point(477, 150);
            this.More_BtnEdit.Name = "More_BtnEdit";
            this.More_BtnEdit.Size = new System.Drawing.Size(103, 38);
            this.More_BtnEdit.TabIndex = 21;
            this.More_BtnEdit.Text = "Sửa";
            this.More_BtnEdit.UseVisualStyleBackColor = false;
            this.More_BtnEdit.Click += new System.EventHandler(this.More_BtnEdit_Click);
            // 
            // More_NuNV
            // 
            this.More_NuNV.BackColor = System.Drawing.Color.LightPink;
            this.More_NuNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_NuNV.ForeColor = System.Drawing.Color.White;
            this.More_NuNV.Location = new System.Drawing.Point(542, 87);
            this.More_NuNV.Name = "More_NuNV";
            this.More_NuNV.Size = new System.Drawing.Size(38, 38);
            this.More_NuNV.TabIndex = 20;
            this.More_NuNV.Text = "Nữ";
            this.More_NuNV.UseVisualStyleBackColor = false;
            this.More_NuNV.Click += new System.EventHandler(this.More_NuNV_Click);
            // 
            // More_NamNV
            // 
            this.More_NamNV.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.More_NamNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_NamNV.ForeColor = System.Drawing.Color.White;
            this.More_NamNV.Location = new System.Drawing.Point(477, 87);
            this.More_NamNV.Name = "More_NamNV";
            this.More_NamNV.Size = new System.Drawing.Size(59, 38);
            this.More_NamNV.TabIndex = 19;
            this.More_NamNV.Text = "Nam";
            this.More_NamNV.UseVisualStyleBackColor = false;
            this.More_NamNV.Click += new System.EventHandler(this.More_NamNV_Click);
            // 
            // More_ChangePic
            // 
            this.More_ChangePic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.More_ChangePic.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_ChangePic.ForeColor = System.Drawing.Color.White;
            this.More_ChangePic.Location = new System.Drawing.Point(145, 269);
            this.More_ChangePic.Name = "More_ChangePic";
            this.More_ChangePic.Size = new System.Drawing.Size(72, 40);
            this.More_ChangePic.TabIndex = 13;
            this.More_ChangePic.Text = "Thêm";
            this.More_ChangePic.UseVisualStyleBackColor = false;
            this.More_ChangePic.Click += new System.EventHandler(this.More_ChangePic_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.panel1.Controls.Add(this.More_txtHoVaTenNV);
            this.panel1.Controls.Add(this.More_HoVaTenNV);
            this.panel1.Controls.Add(this.More_Out);
            this.panel1.Controls.Add(this.More_Name);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(591, 51);
            this.panel1.TabIndex = 0;
            // 
            // More_HoVaTenNV
            // 
            this.More_HoVaTenNV.AutoSize = true;
            this.More_HoVaTenNV.BackColor = System.Drawing.Color.Transparent;
            this.More_HoVaTenNV.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HoVaTenNV.ForeColor = System.Drawing.Color.Black;
            this.More_HoVaTenNV.Location = new System.Drawing.Point(155, 15);
            this.More_HoVaTenNV.Name = "More_HoVaTenNV";
            this.More_HoVaTenNV.Size = new System.Drawing.Size(130, 21);
            this.More_HoVaTenNV.TabIndex = 15;
            this.More_HoVaTenNV.Text = "Nguyễn Văn Anh";
            this.More_HoVaTenNV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // More_Out
            // 
            this.More_Out.AutoSize = true;
            this.More_Out.BackColor = System.Drawing.Color.Transparent;
            this.More_Out.Font = new System.Drawing.Font("Cooper Black", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_Out.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(119)))));
            this.More_Out.Location = new System.Drawing.Point(552, 15);
            this.More_Out.Name = "More_Out";
            this.More_Out.Size = new System.Drawing.Size(25, 21);
            this.More_Out.TabIndex = 14;
            this.More_Out.Text = "X";
            this.More_Out.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.More_Out.Click += new System.EventHandler(this.More_Out_Click);
            // 
            // More_Name
            // 
            this.More_Name.AutoSize = true;
            this.More_Name.BackColor = System.Drawing.Color.Transparent;
            this.More_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_Name.ForeColor = System.Drawing.Color.Black;
            this.More_Name.Location = new System.Drawing.Point(4, 15);
            this.More_Name.Name = "More_Name";
            this.More_Name.Size = new System.Drawing.Size(157, 21);
            this.More_Name.TabIndex = 13;
            this.More_Name.Text = "Thông tin nhân viên:";
            this.More_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GoTo_Health
            // 
            this.GoTo_Health.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(152)))), ((int)(((byte)(89)))));
            this.GoTo_Health.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GoTo_Health.ForeColor = System.Drawing.Color.White;
            this.GoTo_Health.Location = new System.Drawing.Point(172, 572);
            this.GoTo_Health.Name = "GoTo_Health";
            this.GoTo_Health.Size = new System.Drawing.Size(112, 35);
            this.GoTo_Health.TabIndex = 16;
            this.GoTo_Health.Text = "Sức khỏe";
            this.GoTo_Health.UseVisualStyleBackColor = false;
            this.GoTo_Health.Click += new System.EventHandler(this.GoTo_Health_Click);
            // 
            // More_HopDongNV
            // 
            this.More_HopDongNV.BackColor = System.Drawing.Color.White;
            this.More_HopDongNV.BorderColor = System.Drawing.Color.Black;
            this.More_HopDongNV.BorderRadius = 5;
            this.More_HopDongNV.BorderThickness = 2;
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_Thang);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNv_Out);
            this.More_HopDongNV.Controls.Add(this.label49);
            this.More_HopDongNV.Controls.Add(this.label48);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_ChuKi_HoVaTen);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_ChuKi_Ten);
            this.More_HopDongNV.Controls.Add(this.label47);
            this.More_HopDongNV.Controls.Add(this.label46);
            this.More_HopDongNV.Controls.Add(this.label45);
            this.More_HopDongNV.Controls.Add(this.label44);
            this.More_HopDongNV.Controls.Add(this.label43);
            this.More_HopDongNV.Controls.Add(this.label42);
            this.More_HopDongNV.Controls.Add(this.dateContract);
            this.More_HopDongNV.Controls.Add(this.label40);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_HoVaTen);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_Nam);
            this.More_HopDongNV.Controls.Add(this.label39);
            this.More_HopDongNV.Controls.Add(this.label38);
            this.More_HopDongNV.Controls.Add(this.label37);
            this.More_HopDongNV.Controls.Add(this.label36);
            this.More_HopDongNV.Controls.Add(this.label35);
            this.More_HopDongNV.Controls.Add(this.label34);
            this.More_HopDongNV.Controls.Add(this.label33);
            this.More_HopDongNV.Controls.Add(this.label32);
            this.More_HopDongNV.Controls.Add(this.label31);
            this.More_HopDongNV.Controls.Add(this.label30);
            this.More_HopDongNV.Controls.Add(this.More_HopDongNV_Ngay);
            this.More_HopDongNV.Controls.Add(this.label28);
            this.More_HopDongNV.Controls.Add(this.label27);
            this.More_HopDongNV.Controls.Add(this.label26);
            this.More_HopDongNV.Controls.Add(this.label25);
            this.More_HopDongNV.Controls.Add(this.txtWork);
            this.More_HopDongNV.Controls.Add(this.work);
            this.More_HopDongNV.Controls.Add(this.txtDepartment);
            this.More_HopDongNV.Controls.Add(this.txtGender);
            this.More_HopDongNV.Controls.Add(this.txtDate);
            this.More_HopDongNV.Controls.Add(this.txtID);
            this.More_HopDongNV.Controls.Add(this.label29);
            this.More_HopDongNV.Location = new System.Drawing.Point(235, 68);
            this.More_HopDongNV.Name = "More_HopDongNV";
            this.More_HopDongNV.Size = new System.Drawing.Size(462, 527);
            this.More_HopDongNV.TabIndex = 15;
            // 
            // More_HopDongNV_Thang
            // 
            this.More_HopDongNV_Thang.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_Thang.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_Thang.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_Thang.Location = new System.Drawing.Point(360, 93);
            this.More_HopDongNV_Thang.Name = "More_HopDongNV_Thang";
            this.More_HopDongNV_Thang.Size = new System.Drawing.Size(22, 13);
            this.More_HopDongNV_Thang.TabIndex = 77;
            this.More_HopDongNV_Thang.Text = "01";
            this.More_HopDongNV_Thang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // More_HopDongNv_Out
            // 
            this.More_HopDongNv_Out.AutoSize = true;
            this.More_HopDongNv_Out.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNv_Out.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNv_Out.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(119)))), ((int)(((byte)(119)))));
            this.More_HopDongNv_Out.Location = new System.Drawing.Point(408, 17);
            this.More_HopDongNv_Out.Name = "More_HopDongNv_Out";
            this.More_HopDongNv_Out.Size = new System.Drawing.Size(21, 23);
            this.More_HopDongNv_Out.TabIndex = 15;
            this.More_HopDongNv_Out.Text = "X";
            this.More_HopDongNv_Out.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.More_HopDongNv_Out.Click += new System.EventHandler(this.More_HopDongNv_Out_Click);
            // 
            // label49
            // 
            this.label49.BackColor = System.Drawing.Color.Transparent;
            this.label49.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label49.ForeColor = System.Drawing.Color.Black;
            this.label49.Location = new System.Drawing.Point(118, 330);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(55, 18);
            this.label49.TabIndex = 103;
            this.label49.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label48
            // 
            this.label48.BackColor = System.Drawing.Color.Transparent;
            this.label48.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label48.ForeColor = System.Drawing.Color.Black;
            this.label48.Location = new System.Drawing.Point(34, 466);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(129, 23);
            this.label48.TabIndex = 101;
            this.label48.Text = "NGUYỄN TÂM BÌNH";
            this.label48.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // More_HopDongNV_ChuKi_HoVaTen
            // 
            this.More_HopDongNV_ChuKi_HoVaTen.AutoSize = true;
            this.More_HopDongNV_ChuKi_HoVaTen.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_ChuKi_HoVaTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_ChuKi_HoVaTen.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_ChuKi_HoVaTen.Location = new System.Drawing.Point(275, 466);
            this.More_HopDongNV_ChuKi_HoVaTen.Name = "More_HopDongNV_ChuKi_HoVaTen";
            this.More_HopDongNV_ChuKi_HoVaTen.Size = new System.Drawing.Size(125, 17);
            this.More_HopDongNV_ChuKi_HoVaTen.TabIndex = 100;
            this.More_HopDongNV_ChuKi_HoVaTen.Text = "NGUYỄN VĂN ANH";
            this.More_HopDongNV_ChuKi_HoVaTen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // More_HopDongNV_ChuKi_Ten
            // 
            this.More_HopDongNV_ChuKi_Ten.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_ChuKi_Ten.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_ChuKi_Ten.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_ChuKi_Ten.Location = new System.Drawing.Point(332, 443);
            this.More_HopDongNV_ChuKi_Ten.Name = "More_HopDongNV_ChuKi_Ten";
            this.More_HopDongNV_ChuKi_Ten.Size = new System.Drawing.Size(40, 23);
            this.More_HopDongNV_ChuKi_Ten.TabIndex = 99;
            this.More_HopDongNV_ChuKi_Ten.Text = "ANH";
            this.More_HopDongNV_ChuKi_Ten.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label47
            // 
            this.label47.BackColor = System.Drawing.Color.Transparent;
            this.label47.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.ForeColor = System.Drawing.Color.Black;
            this.label47.Location = new System.Drawing.Point(74, 443);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(40, 23);
            this.label47.TabIndex = 98;
            this.label47.Text = "BÌNH";
            this.label47.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label46
            // 
            this.label46.BackColor = System.Drawing.Color.Transparent;
            this.label46.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.ForeColor = System.Drawing.Color.Black;
            this.label46.Location = new System.Drawing.Point(285, 418);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(139, 23);
            this.label46.TabIndex = 97;
            this.label46.Text = "Người làm hợp đồng ký";
            this.label46.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label45
            // 
            this.label45.BackColor = System.Drawing.Color.Transparent;
            this.label45.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.ForeColor = System.Drawing.Color.Black;
            this.label45.Location = new System.Drawing.Point(39, 420);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(114, 23);
            this.label45.TabIndex = 96;
            this.label45.Text = "T/M Công ty ký";
            this.label45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.Transparent;
            this.label44.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.Black;
            this.label44.Location = new System.Drawing.Point(24, 388);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(251, 13);
            this.label44.TabIndex = 95;
            this.label44.Text = "2. Làm việc chăm chỉ, hết mình, hết tiền, hết của";
            this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.BackColor = System.Drawing.Color.Transparent;
            this.label43.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.ForeColor = System.Drawing.Color.Black;
            this.label43.Location = new System.Drawing.Point(24, 371);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(269, 13);
            this.label43.TabIndex = 94;
            this.label43.Text = "1. Làm việc trong 3 năm tại công ty (Có thể gia hạn)";
            this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label42
            // 
            this.label42.BackColor = System.Drawing.Color.Transparent;
            this.label42.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label42.ForeColor = System.Drawing.Color.Black;
            this.label42.Location = new System.Drawing.Point(25, 354);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(464, 13);
            this.label42.TabIndex = 93;
            this.label42.Text = "Thỏa thuận ký kết hđlđ và cam kết làm đúng những điều khoản sau đây:";
            this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dateContract
            // 
            this.dateContract.BackColor = System.Drawing.Color.Transparent;
            this.dateContract.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateContract.ForeColor = System.Drawing.Color.Black;
            this.dateContract.Location = new System.Drawing.Point(78, 330);
            this.dateContract.Name = "dateContract";
            this.dateContract.Size = new System.Drawing.Size(240, 13);
            this.dateContract.TabIndex = 92;
            this.dateContract.Text = "2005";
            this.dateContract.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label40
            // 
            this.label40.BackColor = System.Drawing.Color.Transparent;
            this.label40.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.ForeColor = System.Drawing.Color.Black;
            this.label40.Location = new System.Drawing.Point(25, 325);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(64, 23);
            this.label40.TabIndex = 91;
            this.label40.Text = "Năm sinh:";
            this.label40.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // More_HopDongNV_HoVaTen
            // 
            this.More_HopDongNV_HoVaTen.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_HoVaTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_HoVaTen.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_HoVaTen.Location = new System.Drawing.Point(78, 303);
            this.More_HopDongNV_HoVaTen.Name = "More_HopDongNV_HoVaTen";
            this.More_HopDongNV_HoVaTen.Size = new System.Drawing.Size(240, 24);
            this.More_HopDongNV_HoVaTen.TabIndex = 90;
            this.More_HopDongNV_HoVaTen.Text = "NGUYỄN VĂN ANH";
            this.More_HopDongNV_HoVaTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // More_HopDongNV_Nam
            // 
            this.More_HopDongNV_Nam.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_Nam.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_Nam.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_Nam.Location = new System.Drawing.Point(407, 93);
            this.More_HopDongNV_Nam.Name = "More_HopDongNV_Nam";
            this.More_HopDongNV_Nam.Size = new System.Drawing.Size(38, 13);
            this.More_HopDongNV_Nam.TabIndex = 89;
            this.More_HopDongNV_Nam.Text = "2025";
            this.More_HopDongNV_Nam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label39
            // 
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.ForeColor = System.Drawing.Color.Black;
            this.label39.Location = new System.Drawing.Point(24, 304);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(50, 23);
            this.label39.TabIndex = 87;
            this.label39.Text = "Ông/Bà: ";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.Transparent;
            this.label38.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.Location = new System.Drawing.Point(24, 246);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(350, 23);
            this.label38.TabIndex = 86;
            this.label38.Text = "Địa chỉ: Ngay cạnh nhà của người viết hợp đồng";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.Transparent;
            this.label37.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.Location = new System.Drawing.Point(25, 287);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(138, 23);
            this.label37.TabIndex = 85;
            this.label37.Text = "Và một bên là:";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.Color.Transparent;
            this.label36.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.Location = new System.Drawing.Point(24, 225);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(334, 23);
            this.label36.TabIndex = 84;
            this.label36.Text = "Đại diện cho: CÔNG TY TNHH MTV XÂY DỰNG TB";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label35
            // 
            this.label35.BackColor = System.Drawing.Color.Transparent;
            this.label35.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.Location = new System.Drawing.Point(24, 207);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(163, 23);
            this.label35.TabIndex = 83;
            this.label35.Text = "Chức vụ: Hưởng ké công ty";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label34
            // 
            this.label34.BackColor = System.Drawing.Color.Transparent;
            this.label34.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.Location = new System.Drawing.Point(58, 186);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(129, 23);
            this.label34.TabIndex = 82;
            this.label34.Text = "NGUYỄN TÂM BÌNH";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label33
            // 
            this.label33.BackColor = System.Drawing.Color.Transparent;
            this.label33.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.ForeColor = System.Drawing.Color.Black;
            this.label33.Location = new System.Drawing.Point(236, 186);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(138, 23);
            this.label33.TabIndex = 81;
            this.label33.Text = "Quốc tịch: Việt Nam";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.Transparent;
            this.label32.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.ForeColor = System.Drawing.Color.Black;
            this.label32.Location = new System.Drawing.Point(25, 186);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(50, 23);
            this.label32.TabIndex = 80;
            this.label32.Text = "Ông: ";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label31
            // 
            this.label31.BackColor = System.Drawing.Color.Transparent;
            this.label31.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.ForeColor = System.Drawing.Color.Black;
            this.label31.Location = new System.Drawing.Point(25, 166);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(138, 23);
            this.label31.TabIndex = 79;
            this.label31.Text = "Chúng tôi, một bên là:";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label30
            // 
            this.label30.BackColor = System.Drawing.Color.Transparent;
            this.label30.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.Location = new System.Drawing.Point(73, 129);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(310, 23);
            this.label30.TabIndex = 78;
            this.label30.Text = "HỢP ĐỒNG LAO ĐỘNG";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // More_HopDongNV_Ngay
            // 
            this.More_HopDongNV_Ngay.BackColor = System.Drawing.Color.Transparent;
            this.More_HopDongNV_Ngay.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_HopDongNV_Ngay.ForeColor = System.Drawing.Color.Black;
            this.More_HopDongNV_Ngay.Location = new System.Drawing.Point(297, 93);
            this.More_HopDongNV_Ngay.Name = "More_HopDongNV_Ngay";
            this.More_HopDongNV_Ngay.Size = new System.Drawing.Size(24, 13);
            this.More_HopDongNV_Ngay.TabIndex = 76;
            this.More_HopDongNV_Ngay.Text = "10";
            this.More_HopDongNV_Ngay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label28
            // 
            this.label28.BackColor = System.Drawing.Color.Transparent;
            this.label28.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.Black;
            this.label28.Location = new System.Drawing.Point(147, 66);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(146, 14);
            this.label28.TabIndex = 74;
            this.label28.Text = "-----------------";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.Transparent;
            this.label27.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.Color.Black;
            this.label27.Location = new System.Drawing.Point(11, 72);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(103, 23);
            this.label27.TabIndex = 73;
            this.label27.Text = "CÔNG TY TB";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label26
            // 
            this.label26.BackColor = System.Drawing.Color.Transparent;
            this.label26.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.Color.Black;
            this.label26.Location = new System.Drawing.Point(67, 43);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(310, 23);
            this.label26.TabIndex = 72;
            this.label26.Text = "Độc lập - Tự do - Hạnh phúc";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.Transparent;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.ForeColor = System.Drawing.Color.Black;
            this.label25.Location = new System.Drawing.Point(67, 21);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(310, 23);
            this.label25.TabIndex = 71;
            this.label25.Text = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtWork
            // 
            this.txtWork.AutoSize = true;
            this.txtWork.BackColor = System.Drawing.Color.Transparent;
            this.txtWork.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWork.Location = new System.Drawing.Point(230, 223);
            this.txtWork.Name = "txtWork";
            this.txtWork.Size = new System.Drawing.Size(0, 25);
            this.txtWork.TabIndex = 70;
            // 
            // work
            // 
            this.work.BackColor = System.Drawing.Color.Transparent;
            this.work.Font = new System.Drawing.Font("VNI-Cooper", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.work.Location = new System.Drawing.Point(174, 220);
            this.work.Name = "work";
            this.work.Size = new System.Drawing.Size(63, 35);
            this.work.TabIndex = 69;
            this.work.Text = "Job:";
            // 
            // txtDepartment
            // 
            this.txtDepartment.AutoSize = true;
            this.txtDepartment.BackColor = System.Drawing.Color.Transparent;
            this.txtDepartment.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(230, 191);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(0, 25);
            this.txtDepartment.TabIndex = 68;
            // 
            // txtGender
            // 
            this.txtGender.BackColor = System.Drawing.Color.Transparent;
            this.txtGender.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGender.Location = new System.Drawing.Point(248, 168);
            this.txtGender.Name = "txtGender";
            this.txtGender.Size = new System.Drawing.Size(176, 23);
            this.txtGender.TabIndex = 67;
            // 
            // txtDate
            // 
            this.txtDate.AutoSize = true;
            this.txtDate.BackColor = System.Drawing.Color.Transparent;
            this.txtDate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDate.Location = new System.Drawing.Point(254, 138);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(0, 25);
            this.txtDate.TabIndex = 66;
            // 
            // txtID
            // 
            this.txtID.AutoSize = true;
            this.txtID.BackColor = System.Drawing.Color.Transparent;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(300, 72);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(0, 25);
            this.txtID.TabIndex = 64;
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.Transparent;
            this.label29.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.ForeColor = System.Drawing.Color.Black;
            this.label29.Location = new System.Drawing.Point(185, 93);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(239, 23);
            this.label29.TabIndex = 75;
            this.label29.Text = "Bình Dương, ngày          tháng          năm\r\n";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // More_NamSinhNV
            // 
            this.More_NamSinhNV.BackColor = System.Drawing.Color.White;
            this.More_NamSinhNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_NamSinhNV.Location = new System.Drawing.Point(246, 111);
            this.More_NamSinhNV.Name = "More_NamSinhNV";
            this.More_NamSinhNV.PlaceholderText = "Năm sinh";
            this.More_NamSinhNV.Size = new System.Drawing.Size(200, 45);
            this.More_NamSinhNV.TabIndex = 18;
            this.More_NamSinhNV.TextValue = "";
            // 
            // More_PhongBanNV
            // 
            this.More_PhongBanNV.DataSource = null;
            this.More_PhongBanNV.DisplayMember = "";
            this.More_PhongBanNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_PhongBanNV.LabelText = "Phòng ban";
            this.More_PhongBanNV.Location = new System.Drawing.Point(246, 213);
            this.More_PhongBanNV.Name = "More_PhongBanNV";
            this.More_PhongBanNV.SelectedValue = null;
            this.More_PhongBanNV.Size = new System.Drawing.Size(200, 45);
            this.More_PhongBanNV.TabIndex = 16;
            this.More_PhongBanNV.TextValue = "";
            this.More_PhongBanNV.ValueMember = "";
            // 
            // More_CongViecNV
            // 
            this.More_CongViecNV.DataSource = null;
            this.More_CongViecNV.DisplayMember = "";
            this.More_CongViecNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_CongViecNV.LabelText = "Vị trí công việc";
            this.More_CongViecNV.Location = new System.Drawing.Point(246, 162);
            this.More_CongViecNV.Name = "More_CongViecNV";
            this.More_CongViecNV.SelectedValue = null;
            this.More_CongViecNV.Size = new System.Drawing.Size(200, 45);
            this.More_CongViecNV.TabIndex = 15;
            this.More_CongViecNV.TextValue = "";
            this.More_CongViecNV.ValueMember = "";
            // 
            // More_MaNV
            // 
            this.More_MaNV.BackColor = System.Drawing.Color.White;
            this.More_MaNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_MaNV.Location = new System.Drawing.Point(246, 60);
            this.More_MaNV.Name = "More_MaNV";
            this.More_MaNV.PlaceholderText = "Mã Nhân Viên";
            this.More_MaNV.Size = new System.Drawing.Size(200, 45);
            this.More_MaNV.TabIndex = 14;
            this.More_MaNV.TextValue = "";
            // 
            // Find_PhongBan
            // 
            this.Find_PhongBan.BackColor = System.Drawing.Color.White;
            this.Find_PhongBan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Find_PhongBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Find_PhongBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Find_PhongBan.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find_PhongBan.ForeColor = System.Drawing.Color.Black;
            this.Find_PhongBan.FormattingEnabled = true;
            this.Find_PhongBan.Items.AddRange(new object[] {
            "Phòng ban"});
            this.Find_PhongBan.Location = new System.Drawing.Point(582, 80);
            this.Find_PhongBan.Name = "Find_PhongBan";
            this.Find_PhongBan.Size = new System.Drawing.Size(189, 30);
            this.Find_PhongBan.TabIndex = 7;
            // 
            // Find_Gender
            // 
            this.Find_Gender.BackColor = System.Drawing.Color.White;
            this.Find_Gender.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Find_Gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Find_Gender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Find_Gender.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find_Gender.ForeColor = System.Drawing.Color.Black;
            this.Find_Gender.FormattingEnabled = true;
            this.Find_Gender.Items.AddRange(new object[] {
            "Tất cả giới tính",
            "Nam",
            "Nữ"});
            this.Find_Gender.Location = new System.Drawing.Point(445, 80);
            this.Find_Gender.Name = "Find_Gender";
            this.Find_Gender.Size = new System.Drawing.Size(108, 30);
            this.Find_Gender.TabIndex = 6;
            // 
            // Find_Name
            // 
            this.Find_Name.BackColor = System.Drawing.Color.White;
            this.Find_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find_Name.Location = new System.Drawing.Point(235, 87);
            this.Find_Name.Name = "Find_Name";
            this.Find_Name.PlaceholderText = "Tên nhân viên";
            this.Find_Name.ShowUnderline = true;
            this.Find_Name.Size = new System.Drawing.Size(180, 23);
            this.Find_Name.TabIndex = 5;
            this.Find_Name.TextValue = "";
            // 
            // Find_CongViec
            // 
            this.Find_CongViec.BackColor = System.Drawing.Color.White;
            this.Find_CongViec.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Find_CongViec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Find_CongViec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Find_CongViec.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Find_CongViec.ForeColor = System.Drawing.Color.Black;
            this.Find_CongViec.FormattingEnabled = true;
            this.Find_CongViec.Items.AddRange(new object[] {
            "Vị trí công việc"});
            this.Find_CongViec.Location = new System.Drawing.Point(33, 80);
            this.Find_CongViec.Name = "Find_CongViec";
            this.Find_CongViec.Size = new System.Drawing.Size(180, 30);
            this.Find_CongViec.TabIndex = 3;
            // 
            // More_Pic
            // 
            this.More_Pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.More_Pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.More_Pic.Location = new System.Drawing.Point(40, 87);
            this.More_Pic.Name = "More_Pic";
            this.More_Pic.Size = new System.Drawing.Size(186, 232);
            this.More_Pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.More_Pic.TabIndex = 1;
            this.More_Pic.TabStop = false;
            // 
            // More_txtHoVaTenNV
            // 
            this.More_txtHoVaTenNV.BackColor = System.Drawing.Color.White;
            this.More_txtHoVaTenNV.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.More_txtHoVaTenNV.Location = new System.Drawing.Point(159, -3);
            this.More_txtHoVaTenNV.Name = "More_txtHoVaTenNV";
            this.More_txtHoVaTenNV.PlaceholderText = "Họ và tên";
            this.More_txtHoVaTenNV.Size = new System.Drawing.Size(200, 48);
            this.More_txtHoVaTenNV.TabIndex = 25;
            this.More_txtHoVaTenNV.TextValue = "";
            // 
            // HRM_Infor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.More_HopDongNV);
            this.Controls.Add(this.More_Infor);
            this.Controls.Add(this.Add_Button);
            this.Controls.Add(this.ExportExcel);
            this.Controls.Add(this.Find_BTN);
            this.Controls.Add(this.Find_PhongBan);
            this.Controls.Add(this.Find_Gender);
            this.Controls.Add(this.Find_Name);
            this.Controls.Add(this.Find_CongViec);
            this.Controls.Add(this.NameTab_Infor);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.GoTo_Health);
            this.Name = "HRM_Infor";
            this.Size = new System.Drawing.Size(930, 630);
            this.Load += new System.EventHandler(this.Infor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.More_Infor.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.More_HopDongNV.ResumeLayout(false);
            this.More_HopDongNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.More_Pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label NameTab_Infor;
        private FlatComboBox Find_CongViec;
        private PlaceholderTextBox Find_Name;
        private FlatComboBox Find_Gender;
        private FlatComboBox Find_PhongBan;
        private System.Windows.Forms.Button Find_BTN;
        private System.Windows.Forms.Button ExportExcel;
        private System.Windows.Forms.Button Add_Button;
        private System.Windows.Forms.Panel More_Infor;
        private System.Windows.Forms.Button More_ChangePic;
        private System.Windows.Forms.PictureBox More_Pic;
        private UpPlaceHolderTextBox More_MaNV;
        private LabeledComboBox More_CongViecNV;
        private LabeledComboBox More_PhongBanNV;
        private System.Windows.Forms.Button More_NamNV;
        private UpPlaceHolderTextBox More_NamSinhNV;
        private System.Windows.Forms.Button More_XemHopDong;
        private System.Windows.Forms.Button More_BtnEditOK;
        private System.Windows.Forms.Button More_BtnEdit;
        private System.Windows.Forms.Button More_NuNV;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label txtID;
        private System.Windows.Forms.Label txtDate;
        private System.Windows.Forms.Label txtGender;
        private System.Windows.Forms.Label txtDepartment;
        private System.Windows.Forms.Label work;
        private System.Windows.Forms.Label txtWork;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label More_HopDongNV_Ngay;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label More_HopDongNV_Nam;
        private System.Windows.Forms.Label More_HopDongNV_HoVaTen;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label dateContract;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label More_HopDongNV_ChuKi_Ten;
        private System.Windows.Forms.Label More_HopDongNV_ChuKi_HoVaTen;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.Label More_HopDongNv_Out;
        private System.Windows.Forms.Label More_HopDongNV_Thang;
        private Custom.RoundedPanel More_HopDongNV;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button More_BtnDel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label More_HoVaTenNV;
        private System.Windows.Forms.Label More_Out;
        private System.Windows.Forms.Label More_Name;
        private System.Windows.Forms.Button Add_Button_OK;
        private System.Windows.Forms.Button GoTo_Health;
        private UpPlaceHolderTextBox More_txtHoVaTenNV;
    }
}
