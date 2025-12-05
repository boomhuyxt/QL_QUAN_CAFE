using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_QUAN_CAFE
{
    public partial class TRANGHU : Form
    {
        public TRANGHU()
        {
            InitializeComponent();

            if (dataGridView_banoder.Columns.Count == 0)
            {
                dataGridView_banoder.Columns.Add("Column1", "Tên");
                dataGridView_banoder.Columns.Add("Column2", "Giá");
            }
        }

        void ThemMon(string ten, int gia)
        {
            dataGridView_banoder.Rows.Add(ten, gia);
            TinhTongTien();
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            // xóa các trong DataGridView
            if (dataGridView_banoder.SelectedRows.Count > 0)
            {
                dataGridView_banoder.Rows.RemoveAt(
                    dataGridView_banoder.SelectedRows[0].Index
                );
                TinhTongTien();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
            }

        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            // thêm các trong DataGridView
            string ten = Convert.ToString(dataGridView_banoder.CurrentRow.Cells[0].Value);
            string gia = Convert.ToString(dataGridView_banoder.CurrentRow.Cells[1].Value);

            if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(gia))
            {
                MessageBox.Show("Hãy nhập Tên và Giá trên bảng trước khi bấm Thêm!","thông báo");
            }
            else
            {
                MessageBox.Show("Đã thêm món thành công!");
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            // sửa các trong DataGridView
            if (dataGridView_banoder.SelectedRows.Count > 0)
            {
                MessageBox.Show("Bạn có thể sửa trực tiếp trên bảng!");
                dataGridView_banoder.Refresh();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng để sửa!");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ThemMon("Trà sữa socola", 20000);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ThemMon("Trà sữa chân châu", 20000);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ThemMon("Trà sữa xoài", 20000);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ThemMon("Trà sữa trái cây", 20000);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            ThemMon("Matcha latte", 18000);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            ThemMon("Trà sữa dâu", 20000);
        }

        private void dataGridView_banoder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // hiển thị dữ liệu lên các tên dữa liệu khi bấn vào các hình ảnh ở trên vói tên là cột Column1 , giá là Column2
            if (e.RowIndex >= 0)
            {
                dataGridView_banoder.CurrentRow.Selected = true;
            }
        }

        void TinhTongTien()
        {
            int tong = 0;

            for (int i = 0; i < dataGridView_banoder.Rows.Count; i++)
            {
                if (dataGridView_banoder.Rows[i].Cells[1].Value != null)
                {
                    int gia = 0;
                    int.TryParse(dataGridView_banoder.Rows[i].Cells[1].Value.ToString(), out gia);
                    tong += gia;
                }
            }

            text_tongtien.Text = tong.ToString("N0") + " đ";
        }

        private void text_tongtien_TextChanged(object sender, EventArgs e)
        {
            // tính tổng tiền khi có sự thay đổi trong DataGridView
            TinhTongTien();
        }
    }
}
