using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUnivercity.Models
{
	public class Course
	{
		[DatabaseGenerated(DatabaseGeneratedOption.None)] //Отключить автоинкремент
		public int CourseID { get; set; }

		public string Title { get; set; }
		public int Credits { get; set; }

		//Navigation properties
		public ICollection<Enrollment> Enrollments { get; set; }
	}
}
