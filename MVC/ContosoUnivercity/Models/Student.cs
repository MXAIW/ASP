namespace ContosoUnivercity.Models
{
	public class Student
	{
		public int ID { get; set; }
		public string lastName { get; set; }
		public string firstName { get; set; }
		public DateTime EnrollmentDate { get; set; } // Дата поступления

		//Navigation Properties
	}
}
