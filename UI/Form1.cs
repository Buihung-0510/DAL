using BLL;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService sv = new StudentService(new StudentRepository());
        private int _selectedStudentId = 0;

        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadClassesAsync();
            await LoadStudentsAsync();
        }

        private async Task LoadClassesAsync()
        {
            try
            {
                List<Class> classes = await sv.LayDanhSachLopAsync();
                cboClass.DataSource = classes;
                cboClass.DisplayMember = "Name";
                cboClass.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lớp: " + ex.Message);
            }
        }

        private async Task LoadStudentsAsync()
        {
            try
            {
                List<Student> students = await sv.LayDanhSachAsync();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await LoadStudentsAsync();
        }

        // Đổ dữ liệu dòng đang chọn lên ô nhập để phục vụ SỬA / XÓA
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Student student)
            {
                _selectedStudentId = student.Id;
                txtFullName.Text = student.FullName;
                txtGrade.Text = student.Grade.ToString();
                cboClass.SelectedValue = student.ClassId;
            }
        }

        // Chức năng thêm 
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out string fullName, out double grade, out int classId))
                return;

            try
            {
                await sv.ThemAsync(fullName, grade, classId); // Gọi BLL -> DAL thêm mới
                ClearInputs();
                await LoadStudentsAsync();
                MessageBox.Show("Thêm sinh viên thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }


        // Chức năng sửa 
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId <= 0 && dataGridView1.CurrentRow?.DataBoundItem is Student current)
            {
                _selectedStudentId = current.Id;
                txtFullName.Text = current.FullName;
                txtGrade.Text = current.Grade.ToString();
                cboClass.SelectedValue = current.ClassId;
            }

            if (_selectedStudentId <= 0)
            {
                MessageBox.Show("Hãy chọn sinh viên trên bảng để sửa.");
                return;
            }

            if (!TryGetInput(out string fullName, out double grade, out int classId))
                return;

            try
            {
                await sv.SuaAsync(_selectedStudentId, fullName, grade, classId); // Gọi BLL -> DAL cập nhật
                await LoadStudentsAsync();
                MessageBox.Show("Cập nhật thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }


        // Chức Năng xóa 
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (_selectedStudentId <= 0 && dataGridView1.CurrentRow?.DataBoundItem is Student current)
            {
                _selectedStudentId = current.Id;
            }

            if (_selectedStudentId <= 0)
            {
                MessageBox.Show("Hãy chọn sinh viên trên bảng để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                await sv.XoaAsync(_selectedStudentId); // Gọi BLL -> DAL xóa theo Id
                ClearInputs();
                await LoadStudentsAsync();
                MessageBox.Show("Xóa thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }
       

        private bool TryGetInput(out string fullName, out double grade, out int classId)
        {
            fullName = txtFullName.Text;
            classId = cboClass.SelectedValue is int id ? id : 0;

            if (!double.TryParse(txtGrade.Text, out grade))
            {
                MessageBox.Show("Điểm phải là số hợp lệ.");
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            _selectedStudentId = 0;
            txtFullName.Clear();
            txtGrade.Clear();
        }
    }
}