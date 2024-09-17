using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDSApp.Models
{
    [Table("flooddata")]
    public class FloodData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column(TypeName = "nchar(100)")]
        public string? Sensor1 { get; set; }

        [Column(TypeName = "nchar(100)")]
        public string? Sensor2 { get; set; }

        [Column(TypeName = "nchar(100)")]
        public string? Sensor3 { get; set; }
    }
}
