using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PriceMonitor.Console.Context.MainDB.Domain
{
    [Table("tbl_User_Notifications")]
    public class UserNotifications
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("ProductID")]
        public int ProductID { get; set; }

        [Column("Supplier")]
        public string Supplier {  get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("Phone")]
        public string Phone { get; set; }

        [Column("AllNotifications")]
        public bool AllNotifications { get; set; }

        [Column("TargetPrice")]
        public decimal TargetPrice { get; set; }

        [Column("Active")]
        public bool Active { get; set; }
    }
}