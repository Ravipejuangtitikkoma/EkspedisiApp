using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EkspedisiApp.Models
{
    public class Courier
    {
        [Key]
        public int ID { get; set; }// kita berikan primary key dengan memberikan [Key]

        [Required]
        public string Nama { get; set; }

        public string No_Hp { get; set; }

        public string Wilayah { get; set; }

        //Relasi
        public ICollection<Shipment> Shipments { get; set; }


    }
}
