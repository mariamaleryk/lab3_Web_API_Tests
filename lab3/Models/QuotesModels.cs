using System.Collections.Generic;

namespace lab3.Models
{
    public class EchoesQuote
    {
        public int id { get; set; }
        public string lang { get; set; }
        public string author { get; set; }
        public string quote { get; set; }
    }

    public class EchoesPagination
    {
        public int total { get; set; }
        public int page { get; set; }
        public int perPage { get; set; }
        public int totalPages { get; set; }
    }

    public class EchoesListResponse
    {
        public List<EchoesQuote> data { get; set; }
        public EchoesPagination pagination { get; set; }
    }
}