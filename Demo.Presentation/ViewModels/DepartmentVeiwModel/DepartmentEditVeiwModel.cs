namespace BLL.ViewModels.DepartmentVeiwModel
{
    public class DepartmentEditVeiwModel
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DateOfCReation { get; set; }
    }
}
