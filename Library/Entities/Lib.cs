
namespace Library.Entities
{
    public class Lib
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public List<T_Card> T_Cards { get; set; }
        public List<S_Card> S_Cards { get; set; }

    }
}
