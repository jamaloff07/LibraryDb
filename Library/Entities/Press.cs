namespace Library.Entities
{
    public class Press
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> Books { get; set; }

    }
}
