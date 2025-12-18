using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Display();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }


        public void Display()
        {
            tblNhanVien.DataSource = GetAllNhanVies().ToList();
        }
       

         public List<NhanVien> GetAllNhanVies()
        {
            HttpClient client = new HttpClient(

            )
            {
                BaseAddress = new Uri("http://localhost:8080/api/")
            };

            var res = client.GetAsync("NhanVien").Result;

            return res.IsSuccessStatusCode ? res.Content.ReadAsAsync<List<NhanVien>>().Result : null;

        }

        private void tblNhanVien_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = e.RowIndex;
            if(index >= 0)
            {
                txtMa.Text = tblNhanVien.Rows[index].Cells[0].Value.ToString();
                txtHoTen.Text = tblNhanVien.Rows[index].Cells[1].Value.ToString();
                txtTrinhDo.Text = tblNhanVien.Rows[index].Cells[2].Value.ToString();
                txtLuong.Text = tblNhanVien.Rows[index].Cells[3].Value.ToString();
            }
        }

        public NhanVien GetNhanVien()
        {
            NhanVien nhanVien = new NhanVien();
            nhanVien.MaNV = txtMa.Text;
            nhanVien.HoTen = txtHoTen.Text;
            nhanVien.TrinhDo = txtTrinhDo.Text;
            nhanVien.Luong = txtLuong.Text;
            return nhanVien;
        }

        public bool Add(NhanVien nv)
        {
            HttpClient client = new HttpClient(

           )
            {
                BaseAddress = new Uri("http://localhost:8080/api/")
            };
            var res = client.PostAsJsonAsync("NhanVien", nv).Result;
            return res.IsSuccessStatusCode;
        }

        public bool Edit(NhanVien nv)
        {
            HttpClient client = new HttpClient(

           )
            {
                BaseAddress = new Uri("http://localhost:8080/api/")
            };
            var res = client.PutAsJsonAsync("NhanVien", nv).Result;
            return res.IsSuccessStatusCode;
        }

        public bool Delete(string ma)
        {
            HttpClient client = new HttpClient(

           )
            {
                BaseAddress = new Uri("http://localhost:8080/api/")
            };
            var res = client.DeleteAsync("NhanVien?ma=" + ma).Result;
            return res.IsSuccessStatusCode;
        }

        public NhanVien Search(string ma)
        {
            HttpClient client = new HttpClient(

           )
            {
                BaseAddress = new Uri("http://localhost:8080/api/")
            };
            var res = client.GetAsync("NhanVien?ma=" + ma).Result;
            return res.IsSuccessStatusCode ? res.Content.ReadAsAsync<NhanVien>().Result : null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!Add(GetNhanVien()))
            {
                MessageBox.Show("Không thêm được nhân viên");
                return;
            }
            Display();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!Edit(GetNhanVien()))
            {
                MessageBox.Show("Không sửa được nhân viên");
                return;
            }
            Display();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
        "Bạn có chắc chắn xóa không!",
        "Thông báo",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

            if (confirm == DialogResult.No)
                return;

            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Vui lòng nhập/chọn mã nhân viên cần xóa.");
                return;
            }

            if (!Delete(txtMa.Text.Trim()))
            {
                MessageBox.Show("Không xóa được nhân viên");
                return;
            }

            MessageBox.Show("Xóa nhân viên thành công!");
            Display();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {

            List<NhanVien> list = new List<NhanVien>();

            list.Add(Search(txtMa.Text));

           tblNhanVien.DataSource = list.ToList();

            if(Search(txtMa.Text) == null)
            {
                MessageBox.Show("Không tìm được nhân viên");
                return;
            }


        }
    }
}
