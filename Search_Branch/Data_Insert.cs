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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Search_Branch
{
    public partial class Data_Insert : Form
    {
        private string ConnStr = "Server=localhost;Database=smc;Integrated Security=true";
        public Data_Insert()
        {
            InitializeComponent();
        }

        private async void Btn_Save_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                await conn.OpenAsync();
                cmd.Connection = conn;
                cmd.CommandText = @"
            INSERT INTO exam
            (수험번호, 부서, 성명, 학력, 영어, 수학, 전형구분)
            VALUES
            (@수험번호, @부서, @성명, @학력, @영어, @수학, @전형구분)
        ";

                cmd.Parameters.AddWithValue("@수험번호", Tb_Num.Text);
                cmd.Parameters.AddWithValue("@부서", Cb_Branch.Text);
                cmd.Parameters.AddWithValue("@성명", Tb_Name.Text);
                cmd.Parameters.AddWithValue("@학력", Tb_Education.Text);
                cmd.Parameters.AddWithValue("@영어", Tb_English.Text);
                cmd.Parameters.AddWithValue("@수학", Tb_Math.Text);
                cmd.Parameters.AddWithValue("@전형구분", Tb_Cartegory.Text);

                int affectedRows = await cmd.ExecuteNonQueryAsync();
                if (affectedRows > 0)
                {
                    MessageBox.Show("데이터가 성공적으로 삽입되었습니다.");
                }
                else
                {
                    MessageBox.Show("데이터 삽입에 실패했습니다.");
                }
            }
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
