using System.Collections.Generic;
namespace WebApplication3.Models
{
    public class Profession
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List <Member> Members { get; set; }
    }
}
