using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoCharger_Repaso.Model
{
    public class Charger
    {
        [Key]
        public int Id { get; set; }

        [Required, Range(0, 3)]
        public int Type { get; set; }

        [Range(1, 350)]
        public int MaxPower { get; set; }

        public bool IsOccupied { get; set; } = false;


        public int StationId { get; set; }

        [ForeignKey("StationId")]
        public virtual Station StationCarga {get; set; }
    }
}
