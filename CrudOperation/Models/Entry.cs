using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CrudOperation.Models
{
    public class Entry
    {
        public int Id { get; set; }
        public string Account { get; set; }
        public string Narration { get; set; }
        public string Currency { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Debit { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}