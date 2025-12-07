using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PriceMonitor.Console.Context.MainDB.Domain
{
    [Table("tbl_ScrapeConfig")]
    public class ScrapeConfig
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("SupplierName")]
        public string Name { get; set; }
       
        [Column("DefaultUrl")]
        public string DefaultUrl { get; set; }

        [Column("HtmlSelector")]
        public string HtmlSelector { get; set; }

        [Column("Active")]
        public bool Active { get; set; }

    }
}
