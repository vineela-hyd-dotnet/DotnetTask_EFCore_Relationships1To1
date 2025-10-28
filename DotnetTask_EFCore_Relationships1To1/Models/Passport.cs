using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotnetTask_EFCore_Relationships1To1.Models
{
    public class Passport
    {
        [Key]
        [ForeignKey("Person")]  
        public int PersonId { get; set; }

        [Required]
        public string PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

      
        public Person Person { get; set; }
    }
}
