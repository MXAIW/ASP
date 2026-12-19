using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ContosoUniversity.Models
{
	[PrimaryKey(nameof(InstructorID), nameof(CourseID))]
	public class CourseAssignment
	{
		public int InstructorID { get; set; }
		public int CourseID { get; set; }

		//Navigation properties:
		public Instructor Instructor { get; set; }
		public Course Course { get; set; }
	}
}
