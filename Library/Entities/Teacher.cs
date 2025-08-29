namespace Library.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int DepId { get; set; }

        public Department Department { get; set; }
        public List<T_Card> T_Cards { get; set; }
    }
}
