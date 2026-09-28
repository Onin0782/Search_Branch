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
    public partial class Main : Form
    {
        private string ConnStr = "Server=localhost;Database=smc;Integrated Security=true";
        public Main()
        {
            InitializeComponent();
        }

        private async void Btn_Load_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "SELECT * FROM exam_emp";

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        Lv_ExamEmp.Items.Clear();

                        while (await reader.ReadAsync())
                        {
                            ListViewItem item =
                                new ListViewItem(reader["수험번호"].ToString());

                            item.SubItems.Add(reader["부서"].ToString());
                            item.SubItems.Add(reader["성명"].ToString());
                            item.SubItems.Add(reader["주민등록번호"].ToString());
                            item.SubItems.Add(reader["우편번호"].ToString());
                            item.SubItems.Add(reader["주소"].ToString());

                            Lv_ExamEmp.Items.Add(item);
                        }
                    }
                }

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "SELECT * FROM exam";

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        Dgv_Exam.Rows.Clear();
                        Dgv_Exam.Columns.Clear();

                        Dgv_Exam.Columns.Add("수험번호", "수험번호");
                        Dgv_Exam.Columns.Add("부서", "부서");
                        Dgv_Exam.Columns.Add("성명", "성명");
                        Dgv_Exam.Columns.Add("학력", "학력");
                        Dgv_Exam.Columns.Add("영어", "영어");
                        Dgv_Exam.Columns.Add("수학", "수학");
                        Dgv_Exam.Columns.Add("전형구분", "전형구분");

                        while (await reader.ReadAsync())
                        {
                            Dgv_Exam.Rows.Add(
                                reader["수험번호"].ToString(),
                                reader["부서"].ToString(),
                                reader["성명"].ToString(),
                                reader["학력"].ToString(),
                                reader["영어"].ToString(),
                                reader["수학"].ToString(),
                                reader["전형구분"].ToString()
                            );
                        }
                    }
                }
            }
        }

        private void Btn_Insert_Click(object sender, EventArgs e)
        {
            Data_Insert data_insert = new Data_Insert();
            data_insert.Show();
        }
        private void Btn_Update_Click(object sender, EventArgs e)
        {
            if (Dgv_Exam.CurrentRow == null || Dgv_Exam.CurrentRow.IsNewRow)
            {
                MessageBox.Show("수정할 데이터를 선택하세요.");
                return;
            }

            DataGridViewRow row = Dgv_Exam.CurrentRow;

            string examNo = row.Cells["수험번호"].Value?.ToString();
            string branch = row.Cells["부서"].Value?.ToString();
            string name = row.Cells["성명"].Value?.ToString();
            string education = row.Cells["학력"].Value?.ToString();
            string english = row.Cells["영어"].Value?.ToString();
            string math = row.Cells["수학"].Value?.ToString();
            string category = row.Cells["전형구분"].Value?.ToString();

            Data_Update dataUpdate = new Data_Update(
                examNo,
                branch,
                name,
                education,
                english,
                math,
                category
            );

            dataUpdate.Show();
        }

        private async void Btn_Delete_Click(object sender, EventArgs e)
        {
            if (Dgv_Exam.CurrentRow == null || Dgv_Exam.CurrentRow.IsNewRow)
            {
                MessageBox.Show("삭제할 항목을 선택하세요.");
                return;
            }

            string examNo =
                Dgv_Exam.CurrentRow.Cells["수험번호"].Value?.ToString();

            if (string.IsNullOrEmpty(examNo))
            {
                MessageBox.Show("수험번호를 확인할 수 없습니다.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                await conn.OpenAsync();

                cmd.Connection = conn;
                cmd.CommandText =
                    "DELETE FROM exam WHERE 수험번호 = @수험번호";

                cmd.Parameters.AddWithValue("@수험번호", examNo);

                int affectedRows = await cmd.ExecuteNonQueryAsync();

                if (affectedRows > 0)
                {
                    MessageBox.Show("데이터가 성공적으로 삭제되었습니다.");

                    Dgv_Exam.Rows.Remove(Dgv_Exam.CurrentRow);
                }
                else
                {
                    MessageBox.Show("데이터 삭제에 실패했습니다.");
                }
            }
        }

        private async void Btn_Search_Click(object sender, EventArgs e)
        {
            string branch = Cb_Branch.Text.Trim();
            string name = Tb_Name.Text.Trim();

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand())
            {
                await conn.OpenAsync();

                cmd.Connection = conn;

                if (string.IsNullOrEmpty(name))
                {
                    cmd.CommandText = @"
                SELECT *
                FROM exam
                WHERE 부서 = @부서
            ";

                    cmd.Parameters.AddWithValue("@부서", branch);
                }
                else
                {
                    cmd.CommandText = @"
                SELECT *
                FROM exam
                WHERE 부서 = @부서
                AND 성명 LIKE @성명
            ";

                    cmd.Parameters.AddWithValue("@부서", branch);
                    cmd.Parameters.AddWithValue("@성명", "%" + name + "%");
                }

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    Dgv_Exam.Rows.Clear();

                    while (await reader.ReadAsync())
                    {
                        Dgv_Exam.Rows.Add(
                            reader["수험번호"].ToString(),
                            reader["부서"].ToString(),
                            reader["성명"].ToString(),
                            reader["학력"].ToString(),
                            reader["영어"].ToString(),
                            reader["수학"].ToString(),
                            reader["전형구분"].ToString()
                        );
                    }
                }
            }
        }

        private void Dgv_Exam_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = Dgv_Exam.Rows[e.RowIndex];
                Cb_Branch.Text = row.Cells["부서"].Value?.ToString();
                Tb_Name.Text = row.Cells["성명"].Value?.ToString();
            }
        }

        private void Lv_ExamEmp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Lv_ExamEmp.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = Lv_ExamEmp.SelectedItems[0];
                Cb_Branch.Text = selectedItem.SubItems[1].Text;
                Tb_Name.Text = selectedItem.SubItems[2].Text;
            }
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
