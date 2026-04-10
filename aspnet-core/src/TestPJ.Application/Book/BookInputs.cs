namespace TestPJ.Book
{
    public class CreateBookInput
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quanlity { get; set; }
        public bool status { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }

    public class UpdateBookInput : CreateBookInput
    {
        public int Id { get; set; }
    }
}
