namespace Search_Branch
{
    partial class Main
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.Dgv_Exam = new System.Windows.Forms.DataGridView();
            this.Lv_ExamEmp = new System.Windows.Forms.ListView();
            this.수험번호 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.부서 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.성명 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.주민등록번호 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.우편번호 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.주소 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Btn_Load = new System.Windows.Forms.Button();
            this.Btn_Insert = new System.Windows.Forms.Button();
            this.Btn_Update = new System.Windows.Forms.Button();
            this.Btn_Delete = new System.Windows.Forms.Button();
            this.Btn_Exit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Btn_Search = new System.Windows.Forms.Button();
            this.Lb_Name = new System.Windows.Forms.Label();
            this.Lb_Branch = new System.Windows.Forms.Label();
            this.Tb_Name = new System.Windows.Forms.TextBox();
            this.Cb_Branch = new System.Windows.Forms.ComboBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_Exam)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Dgv_Exam
            // 
            this.Dgv_Exam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dgv_Exam.Location = new System.Drawing.Point(12, 275);
            this.Dgv_Exam.Name = "Dgv_Exam";
            this.Dgv_Exam.RowHeadersWidth = 51;
            this.Dgv_Exam.RowTemplate.Height = 27;
            this.Dgv_Exam.Size = new System.Drawing.Size(942, 204);
            this.Dgv_Exam.TabIndex = 0;
            this.Dgv_Exam.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_Exam_CellContentClick);
            // 
            // Lv_ExamEmp
            // 
            this.Lv_ExamEmp.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.수험번호,
            this.부서,
            this.성명,
            this.주민등록번호,
            this.우편번호,
            this.주소});
            this.Lv_ExamEmp.HideSelection = false;
            this.Lv_ExamEmp.Location = new System.Drawing.Point(12, 12);
            this.Lv_ExamEmp.Name = "Lv_ExamEmp";
            this.Lv_ExamEmp.Size = new System.Drawing.Size(942, 257);
            this.Lv_ExamEmp.TabIndex = 1;
            this.Lv_ExamEmp.UseCompatibleStateImageBehavior = false;
            this.Lv_ExamEmp.View = System.Windows.Forms.View.Details;
            this.Lv_ExamEmp.SelectedIndexChanged += new System.EventHandler(this.Lv_ExamEmp_SelectedIndexChanged);
            // 
            // 수험번호
            // 
            this.수험번호.Text = "수험번호";
            this.수험번호.Width = 80;
            // 
            // 부서
            // 
            this.부서.Text = "부서";
            this.부서.Width = 70;
            // 
            // 성명
            // 
            this.성명.Text = "성명";
            this.성명.Width = 50;
            // 
            // 주민등록번호
            // 
            this.주민등록번호.Text = "주민등록번호";
            this.주민등록번호.Width = 110;
            // 
            // 우편번호
            // 
            this.우편번호.Text = "우편번호";
            this.우편번호.Width = 80;
            // 
            // 주소
            // 
            this.주소.Text = "주소";
            this.주소.Width = 200;
            // 
            // Btn_Load
            // 
            this.Btn_Load.Font = new System.Drawing.Font("휴먼둥근헤드라인", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Btn_Load.ForeColor = System.Drawing.Color.Green;
            this.Btn_Load.Location = new System.Drawing.Point(20, 526);
            this.Btn_Load.Name = "Btn_Load";
            this.Btn_Load.Size = new System.Drawing.Size(574, 63);
            this.Btn_Load.TabIndex = 2;
            this.Btn_Load.Text = "데이터 로드";
            this.Btn_Load.UseVisualStyleBackColor = true;
            this.Btn_Load.Click += new System.EventHandler(this.Btn_Load_Click);
            // 
            // Btn_Insert
            // 
            this.Btn_Insert.Location = new System.Drawing.Point(21, 485);
            this.Btn_Insert.Name = "Btn_Insert";
            this.Btn_Insert.Size = new System.Drawing.Size(139, 38);
            this.Btn_Insert.TabIndex = 3;
            this.Btn_Insert.Text = "삽입";
            this.Btn_Insert.UseVisualStyleBackColor = true;
            this.Btn_Insert.Click += new System.EventHandler(this.Btn_Insert_Click);
            // 
            // Btn_Update
            // 
            this.Btn_Update.Location = new System.Drawing.Point(166, 485);
            this.Btn_Update.Name = "Btn_Update";
            this.Btn_Update.Size = new System.Drawing.Size(139, 38);
            this.Btn_Update.TabIndex = 4;
            this.Btn_Update.Text = "수정";
            this.Btn_Update.UseVisualStyleBackColor = true;
            this.Btn_Update.Click += new System.EventHandler(this.Btn_Update_Click);
            // 
            // Btn_Delete
            // 
            this.Btn_Delete.Location = new System.Drawing.Point(311, 485);
            this.Btn_Delete.Name = "Btn_Delete";
            this.Btn_Delete.Size = new System.Drawing.Size(139, 38);
            this.Btn_Delete.TabIndex = 5;
            this.Btn_Delete.Text = "삭제";
            this.Btn_Delete.UseVisualStyleBackColor = true;
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            // 
            // Btn_Exit
            // 
            this.Btn_Exit.Location = new System.Drawing.Point(455, 485);
            this.Btn_Exit.Name = "Btn_Exit";
            this.Btn_Exit.Size = new System.Drawing.Size(139, 38);
            this.Btn_Exit.TabIndex = 6;
            this.Btn_Exit.Text = "종료";
            this.Btn_Exit.UseVisualStyleBackColor = true;
            this.Btn_Exit.Click += new System.EventHandler(this.Btn_Exit_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.Tb_Name);
            this.panel1.Controls.Add(this.Cb_Branch);
            this.panel1.Controls.Add(this.Btn_Search);
            this.panel1.Controls.Add(this.Lb_Name);
            this.panel1.Controls.Add(this.Lb_Branch);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(608, 485);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(346, 108);
            this.panel1.TabIndex = 7;
            // 
            // Btn_Search
            // 
            this.Btn_Search.Location = new System.Drawing.Point(13, 70);
            this.Btn_Search.Name = "Btn_Search";
            this.Btn_Search.Size = new System.Drawing.Size(316, 25);
            this.Btn_Search.TabIndex = 8;
            this.Btn_Search.Text = "검색";
            this.Btn_Search.UseVisualStyleBackColor = true;
            this.Btn_Search.Click += new System.EventHandler(this.Btn_Search_Click);
            // 
            // Lb_Name
            // 
            this.Lb_Name.AutoSize = true;
            this.Lb_Name.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold);
            this.Lb_Name.Location = new System.Drawing.Point(11, 43);
            this.Lb_Name.Name = "Lb_Name";
            this.Lb_Name.Size = new System.Drawing.Size(92, 17);
            this.Lb_Name.TabIndex = 3;
            this.Lb_Name.Text = "이     름 : ";
            // 
            // Lb_Branch
            // 
            this.Lb_Branch.AutoSize = true;
            this.Lb_Branch.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold);
            this.Lb_Branch.Location = new System.Drawing.Point(10, 13);
            this.Lb_Branch.Name = "Lb_Branch";
            this.Lb_Branch.Size = new System.Drawing.Size(92, 17);
            this.Lb_Branch.TabIndex = 2;
            this.Lb_Branch.Text = "부     서 : ";
            // 
            // Tb_Name
            // 
            this.Tb_Name.Location = new System.Drawing.Point(102, 39);
            this.Tb_Name.Name = "Tb_Name";
            this.Tb_Name.Size = new System.Drawing.Size(227, 25);
            this.Tb_Name.TabIndex = 1;
            // 
            // Cb_Branch
            // 
            this.Cb_Branch.FormattingEnabled = true;
            this.Cb_Branch.Items.AddRange(new object[] {
            "부산지점",
            "창원지점",
            "진주지점"});
            this.Cb_Branch.Location = new System.Drawing.Point(102, 10);
            this.Cb_Branch.Name = "Cb_Branch";
            this.Cb_Branch.Size = new System.Drawing.Size(227, 23);
            this.Cb_Branch.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(966, 605);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Btn_Exit);
            this.Controls.Add(this.Btn_Delete);
            this.Controls.Add(this.Btn_Update);
            this.Controls.Add(this.Btn_Insert);
            this.Controls.Add(this.Btn_Load);
            this.Controls.Add(this.Lv_ExamEmp);
            this.Controls.Add(this.Dgv_Exam);
            this.Name = "Main";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_Exam)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Dgv_Exam;
        private System.Windows.Forms.ListView Lv_ExamEmp;
        private System.Windows.Forms.ColumnHeader 수험번호;
        private System.Windows.Forms.ColumnHeader 부서;
        private System.Windows.Forms.ColumnHeader 성명;
        private System.Windows.Forms.ColumnHeader 주민등록번호;
        private System.Windows.Forms.ColumnHeader 우편번호;
        private System.Windows.Forms.ColumnHeader 주소;
        private System.Windows.Forms.Button Btn_Load;
        private System.Windows.Forms.Button Btn_Insert;
        private System.Windows.Forms.Button Btn_Update;
        private System.Windows.Forms.Button Btn_Delete;
        private System.Windows.Forms.Button Btn_Exit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Lb_Name;
        private System.Windows.Forms.Label Lb_Branch;
        private System.Windows.Forms.TextBox Tb_Name;
        private System.Windows.Forms.ComboBox Cb_Branch;
        private System.Windows.Forms.Button Btn_Search;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

