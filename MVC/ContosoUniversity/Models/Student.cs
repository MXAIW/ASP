using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUniversity.Models
{
	public class Student
	{
		public int ID { get; set; }

		[Required]
		[Display(Name = "Фамилия")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string lastName { get; set; }

		[Required]
		[Display(Name = "Имя")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string firstName { get; set; }

		[Required]
		[DisplayName("Дата поступления")]
		[DataType(DataType.Date)]
		[DisplayFormat(DataFormatString = "{0:yyyy.MM.dd}", ApplyFormatInEditMode = true)]
		public DateTime EnrollmentDate { get; set; } // Дата поступления

		//Calculated properties:
		[DisplayName("Студент")]
		public string FullName
		{
			get => $"{lastName} {firstName}";
		}

		//Navigation Properties
		public ICollection<Enrollment> Enrollments { get; set; }
	}
}
