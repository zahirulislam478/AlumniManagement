using Alumni_Management.Application;
using AlumniManagement.Infrastructure.Models;

namespace Alumni_Management.Services
{
    public interface IAlumniService
    {
        Task<Alumnus> GetAlumniByIdAsync(int alumniId);
        Task<IEnumerable<Alumnus>> GetAllAlumniAsync();
        Task<IEnumerable<Alumnus>> SearchAlumniAsync(AlumniSearchDto criteria);
        Task<Alumnus> CreateAlumniAsync(CreateAlumniDto dto);
        Task UpdateAlumniAsync(int alumniId, UpdateAlumniDto dto);
        Task ConvertStudentToAlumniAsync(int studentId);
    }
}
