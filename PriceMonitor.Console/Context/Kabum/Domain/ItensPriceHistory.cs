using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PriceMonitor.Console.Context.Kabum.Domain
{
    [Table("tbl_Itens_Price_History")]
    public class ItensPriceHistory
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("Supplier")]
        public string Supplier { get; set; }

        [Column("ProductID")]
        public int ProductID { get; set; }

        [Column("URL")]
        public string Url { get; set; }

        [Column("ActualPrice")]
        public decimal Price { get; set; }


        [Column("LastPrice")]
        public decimal LastPrice { get; set; }

        [Column("MinimumPrice")]
        public decimal MinimumPrice { get; set; }

        [Column("MaximumPrice")]
        public decimal MaximumPrice { get; set; }

        [Column("ProductPriceVariantPct")]
        public string PriceVariantPct { get; set; }

        [Column("ProductImageURL")]
        public string ProductImage { get; set; }

        [Column("Frequency")]
        public string Frequency {  get; set; }

        [Column("LastRun")]
        public DateTime LastRun { get; set; }

        [Column("NextRun")]
        public DateTime NextRun { get; set; }

    }
}
