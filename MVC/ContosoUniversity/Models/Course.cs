using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUniversity.Models
{
	public class Course
	{
		[DatabaseGenerated(DatabaseGeneratedOption.None)] //Отключить автоинкремент
		public int CourseID { get; set; }
		[StringLength(50, MinimumLength = 3)]
		public string Title { get; set; }
		[Range(0, 5)]
		public int Credits { get; set; }
		public int DepartmentID { get; set; }

		//Navigation properties
		public Department Department { get; set; }
		public ICollection<Enrollment> Enrollments { get; set; }
		public ICollection<CourseAssignment> CourseAssignments { get; set; }
		public List<Instructor> Instructors { get; set; }
	}
}
