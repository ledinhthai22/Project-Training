using System.Collections.Generic;

namespace TestPJ.BorrowBook
{
    public class UpdateMultipleStatusInput
    {
        public List<int> Ids { get; set; }
        public bool Status { get; set; }
    }
}

