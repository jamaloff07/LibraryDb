namespace Library.Entities
{
    public class Department
    {
        public int Id {  get; set; }
        public string Name { get; set; }

        public List<Teacher> Teachers { get; set; }
    }
}
