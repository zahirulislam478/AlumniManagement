using Alumni_Management.Application;
using Alumni_Management.Repository;
using AlumniManagement.Infrastructure.Data;
using AlumniManagement.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Alumni_Management.Services
{
    public class AlumniService : IAlumniService
    {
        private readonly IGenericRepository<Alumnus> _alumniRepository;
        private readonly IGenericRepository<Student> _studentRepository;
        private readonly AlumniDbContext _context;

        public AlumniService(
            IGenericRepository<Alumnus> alumniRepository,
            IGenericRepository<Student> studentRepository,
            AlumniDbContext context)
        {
            _alumniRepository = alumniRepository;
            _studentRepository = studentRepository;
            _context = context;
        }

        // =========================================
        // GET ALUMNI BY ID
        // =========================================
        public async Task<Alumnus> GetAlumniByIdAsync(int alumniId)
        {
            var alumni = await _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Include(a => a.AlumniWorkExperiences)
                .Include(a => a.AlumniEducations)
                .FirstOrDefaultAsync(a => a.AlumniId == alumniId && a.IsActive);

            if (alumni == null)
                throw new Exception("Alumni not found");

            return alumni;
        }

        // =========================================
        // GET ALL ALUMNI
        // =========================================
        public async Task<IEnumerable<Alumnus>> GetAllAlumniAsync()
        {
            return await _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.GraduationYear)
                .ToListAsync();
        }

        // =========================================
        // SEARCH ALUMNI
        // =========================================
        public async Task<IEnumerable<Alumnus>> SearchAlumniAsync(AlumniSearchDto criteria)
        {
            var query = _context.Alumni
                .Include(a => a.Department)
                .Include(a => a.Batch)
                .Where(a => a.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(criteria.Name))
            {
                query = query.Where(a =>
                    a.FirstName.Contains(criteria.Name) ||
                    a.LastName.Contains(criteria.Name));
            }

            if (criteria.BatchId.HasValue)
            {
                query = query.Where(a => a.BatchId == criteria.BatchId.Value);
            }

            if (criteria.DepartmentId.HasValue)
            {
                query = query.Where(a => a.DepartmentId == criteria.DepartmentId.Value);
            }

            if (criteria.GraduationYear.HasValue)
            {
                query = query.Where(a => a.GraduationYear == criteria.GraduationYear.Value);
            }

            return await query.ToListAsync();
        }

        // =========================================
        // CREATE ALUMNI (ADMIN)
        // =========================================
        public async Task<Alumnus> CreateAlumniAsync(CreateAlumniDto dto)
        {
            var alumni = new Alumnus
            {
                InstitutionId = dto.InstitutionId,
                UserId = dto.UserId,
                AlumniIdNumber = dto.AlumniIdNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId,
                ProgramId = dto.ProgramId,
                BatchId = dto.BatchId,
                AdmissionYear = dto.AdmissionYear,
                GraduationYear = dto.GraduationYear,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _context.Alumni.AddAsync(alumni);
            await _context.SaveChangesAsync();

            return alumni;
        }

        // =========================================
        // UPDATE ALUMNI
        // =========================================
        public async Task UpdateAlumniAsync(int alumniId, UpdateAlumniDto dto)
        {
            var alumni = await _context.Alumni.FirstOrDefaultAsync(a => a.AlumniId == alumniId);

            if (alumni == null)
                throw new Exception("Alumni not found");

            alumni.FirstName = dto.FirstName ?? alumni.FirstName;
            alumni.LastName = dto.LastName ?? alumni.LastName;
            alumni.Email = dto.Email ?? alumni.Email;
            alumni.Phone = dto.Phone ?? alumni.Phone;
            alumni.CurrentCompany = dto.CurrentCompany ?? alumni.CurrentCompany;
            alumni.CurrentDesignation = dto.CurrentDesignation ?? alumni.CurrentDesignation;

            if (dto.IsActive.HasValue)
                alumni.IsActive = dto.IsActive.Value;

            alumni.UpdatedAt = DateTime.UtcNow;

            _context.Alumni.Update(alumni);
            await _context.SaveChangesAsync();
        }

        // =========================================
        // CONVERT STUDENT → ALUMNI
        // =========================================
        public async Task ConvertStudentToAlumniAsync(int studentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.StudentId == studentId);

                if (student == null)
                    throw new Exception("Student not found");

                if (student.IsConverted)
                    throw new Exception("Student already converted");

                var alumni = new Alumnus
                {
                    InstitutionId = student.InstitutionId,
                    UserId = student.UserId,
                    StudentId = student.StudentId,
                    AlumniIdNumber = $"ALU-{DateTime.UtcNow.Year}-{student.StudentId}",
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Email = student.Email,
                    Phone = student.Phone,
                    DepartmentId = student.DepartmentId,
                    ProgramId = student.ProgramId,
                    BatchId = student.BatchId,
                    AdmissionYear = student.AdmissionYear,
                    GraduationYear = DateTime.UtcNow.Year,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await _context.Alumni.AddAsync(alumni);

                student.IsConverted = true;
                _context.Students.Update(student);

                var alumniRole = await _context.Roles
                    .FirstOrDefaultAsync(r => r.NormalizedName == "ALUMNI");

                if (alumniRole != null)
                {
                    var userRole = await _context.UserRoles
                        .FirstOrDefaultAsync(ur => ur.UserId == student.UserId);

                    if (userRole != null)
                    {
                        userRole.RoleId = alumniRole.Id;
                        _context.UserRoles.Update(userRole);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    
    }
}
