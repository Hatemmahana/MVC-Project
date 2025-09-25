using DAL.Models.DepartmentModule;

namespace DAL.Data.Configuration
{
    public class DepartmentConfiguration : BaseConfigration<Department>,IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.Id)
        .UseIdentityColumn(10, 10);

            builder.Property(d => d.Name)
                   .HasColumnType("varchar(20)")
                   .IsRequired();

            builder.Property(d => d.Code)
                   .HasColumnType("varchar(20)")
                   .IsRequired();

            base.Configure(builder);



        }
    }
}
