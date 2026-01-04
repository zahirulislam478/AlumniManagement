namespace Alumni_Management.Application
{
    public class UpdateAlumniDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? CurrentCompany { get; set; }
        public string? CurrentDesignation { get; set; }

        public bool? IsActive { get; set; }
    }
}
