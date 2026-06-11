using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using TopSpeed.Domain.Comman;

namespace TopSpeed.Domain.Models
{
    public class VehicleType : BaseModel
    {
        [Required]
        public string Name { get ; set ;}
    }
}
