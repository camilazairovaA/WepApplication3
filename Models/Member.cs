namespace WebApplication3.Models
{
    public class Member
    {
        public int  Id { get; set; }
        public string Name { get; set; }
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
