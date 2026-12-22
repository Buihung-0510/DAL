using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _studentRepository;

        public StudentService(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            return await _studentRepository.LayDanhSachAsync();
        }

        public async Task<List<Class>> LayDanhSachLopAsync()
        {
            return await _studentRepository.LayDanhSachLopAsync();
        }

        public async Task ThemAsync(string fullName, double grade, int classId)
        {
            Validate(fullName, grade, classId);

            var student = new Student
            {
                FullName = fullName.Trim(),
                Grade = grade,
                ClassId = classId
            };
            await _studentRepository.ThemAsync(student);
        }

        public async Task SuaAsync(int id, string fullName, double grade, int classId)
        {
            if (id <= 0)
                throw new ArgumentException("Vui lòng chọn sinh viên cần sửa.");

            Validate(fullName, grade, classId);

            var student = new Student
            {
                Id = id,
                FullName = fullName.Trim(),
                Grade = grade,
                ClassId = classId
            };
            await _studentRepository.SuaAsync(student);
        }

        public async Task XoaAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Vui lòng chọn sinh viên cần xóa.");

            await _studentRepository.XoaAsync(id);
        }

        private static void Validate(string fullName, double grade, int classId)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Họ tên không được để trống.");

            if (grade < 0 || grade > 10)
                throw new ArgumentException("Điểm phải nằm trong khoảng từ 0 đến 10.");

            if (classId <= 0)
                throw new ArgumentException("Vui lòng chọn lớp.");
        }
    }
}