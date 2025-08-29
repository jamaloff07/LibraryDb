namespace Library.Entities
{
    public class T_Card
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int BookId { get; set; }
        public DateTime DateOut { get; set; }
        public DateTime DateIn { get; set; }
        public int LibId { get; set; }

        public Teacher Teacher { get; set; }
        public Book Book { get; set; }
        public Lib Lib { get; set; }
    }
}
