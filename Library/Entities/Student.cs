
namespace Library.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Term {  get; set; }

        public int  GroupId { get; set; }
        public Group Group { get; set; }
        public List<S_Card> S_Cards { get; set; } 
    }
}
