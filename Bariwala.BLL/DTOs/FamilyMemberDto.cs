namespace Bariwala.BLL.DTOs
{
    public class FamilyMemberDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Relationship { get; set; } = "";
        public string? Phone { get; set; }
    }
}
