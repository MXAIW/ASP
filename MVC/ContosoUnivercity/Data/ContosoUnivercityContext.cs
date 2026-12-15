using Microsoft.EntityFrameworkCore;

public class ContosoUnivercityContext(DbContextOptions<ContosoUnivercityContext> options) : DbContext(options)
{
    public DbSet<ContosoUnivercity.Models.Student> Student { get; set; } = default!;
    public DbSet<ContosoUnivercity.Models.Course> Course { get; set; } = default!;
    public DbSet<ContosoUnivercity.Models.Enrollment> Enrollment { get; set; } = default!;
}
