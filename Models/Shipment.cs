using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EkspedisiApp.Models
{
    public class Shipment
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string Resi { get; set; }

        public string Nama_Penerima { get; set; }

        public string Status { get; set; }// Isi nanti: "Delivered", "Pending", dll

        public int Courier_ID { get; set; }

        [ForeignKey("Courier_ID")]
        public Courier Courier { get; set; }
    }
}
