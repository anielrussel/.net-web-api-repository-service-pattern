using System.ComponentModel.DataAnnotations;

namespace RepositoryServicePattern.DTOs
{
    public class EmployeeDto
    {
        public class EmployeeRequestDto
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

            [MaxLength(100)]
            public string MiddleName { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            public string LastName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            public DateTime BirthDate { get; set; }
            public string BirthPlace { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
        }

        public class EmployeeResponseDto
        {
            public int Id { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string MiddleName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public DateTime BirthDate { get; set; }
            public string BirthPlace { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
        }
    }
}
