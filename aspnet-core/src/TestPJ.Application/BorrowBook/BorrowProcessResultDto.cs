using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPJ.BorrowBook
{
    public class BorrowProcessResultDto
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public int? RequestId { get; set; }
    }
}
