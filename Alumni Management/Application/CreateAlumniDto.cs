namespace Alumni_Management.Application
{
    public class CreateAlumniDto
    {
        public int InstitutionId { get; set; }
        public int UserId { get; set; }

        public string AlumniIdNumber { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string? Email { get; set; }
        public string? Phone { get; set; }

        public int DepartmentId { get; set; }
        public int ProgramId { get; set; }
        public int BatchId { get; set; }

        public int AdmissionYear { get; set; }
        public int GraduationYear { get; set; }
    }
}
