using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL
{
    public class StudentRepository
    {
        public async Task<List<Student>> LayDanhSachAsync()
        {
            using (var context = new Models.QLSVDbContext())
            {
                return await context.Students
                    .Include(s => s.Class)
                    .ToListAsync();
            }
        }

        public async Task<List<Class>> LayDanhSachLopAsync()
        {
            using (var context = new Models.QLSVDbContext())
            {
                return await context.Classes.ToListAsync();
            }
        }

        public async Task ThemAsync(Student student)
        {
            using (var context = new Models.QLSVDbContext())
            {
                context.Students.Add(student);
                await context.SaveChangesAsync();
            }
        }

        public async Task SuaAsync(Student student)
        {
            using (var context = new Models.QLSVDbContext())
            {
                var existing = await context.Students.FindAsync(student.Id);
                if (existing == null) return;

                existing.FullName = student.FullName;
                existing.Grade = student.Grade;
                existing.ClassId = student.ClassId;
                await context.SaveChangesAsync();
            }
        }

        public async Task XoaAsync(int id)
        {
            using (var context = new Models.QLSVDbContext())
            {
                var existing = await context.Students.FindAsync(id);
                if (existing == null) return;

                context.Students.Remove(existing);
                await context.SaveChangesAsync();
            }
        }
    }
}