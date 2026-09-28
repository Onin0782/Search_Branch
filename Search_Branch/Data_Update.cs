using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Search_Branch
{
    public partial class Data_Update : Form
    {
        private string ConnStr = "Server=localhost;Database=smc;Integrated Security=true";
        public Data_Update()
        {
            InitializeComponent();
        }
        private string examNo;

        public Data_Update(
            string examNo,
            string branch,
            string name,
            string education,
            string english,
            string math,
            string category)
        {
            InitializeComponent();

            this.examNo = examNo;

            Tb_Num.Text = examNo;
            Cb_Branch.Text = branch;
            Tb_Name.Text = name;
            Tb_Education.Text = education;
            Tb_English.Text = english;
            Tb_Math.Text = math;
            Tb_Cartegory.Text = category;
        }

        private async void Btn_Save_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                await conn.OpenAsync();

                cmd.Connection = conn;

                cmd.CommandText = @"
            UPDATE exam
            SET 부서 = @부서,
                성명 = @성명,
                학력 = @학력,
                영어 = @영어,
                수학 = @수학,
                전형구분 = @전형구분
            WHERE 수험번호 = @수험번호
        ";

                cmd.Parameters.AddWithValue("@부서", Cb_Branch.Text);
                cmd.Parameters.AddWithValue("@성명", Tb_Name.Text);
                cmd.Parameters.AddWithValue("@학력", Tb_Education.Text);
                cmd.Parameters.AddWithValue("@영어", Tb_English.Text);
                cmd.Parameters.AddWithValue("@수학", Tb_Math.Text);
                cmd.Parameters.AddWithValue("@전형구분", Tb_Cartegory.Text);
                cmd.Parameters.AddWithValue("@수험번호", Tb_Num.Text);

                int affectedRows = await cmd.ExecuteNonQueryAsync();

                if (affectedRows > 0)
                {
                    MessageBox.Show("수정 완료");
                    Close();
                }
                else
                {
                    MessageBox.Show("수정 실패");
                }
            }
        }

        private void Btn_Set_Click(object sender, EventArgs e)
        {
            Tb_Num.Clear();
            Cb_Branch.SelectedIndex = 0;
            Tb_Name.Clear();
            Tb_Education.Clear();
            Tb_English.Clear();
            Tb_Math.Clear();
            Tb_Cartegory.Clear();
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
