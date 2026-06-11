using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using TopSpeed.Domain.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TopSpeed.Domain.ViewModel
{
    public class HomePostVM
    {
        public List<Post> Posts { get; set; }
        public string? searchBox { get; set; } = string.Empty;

        public Guid? BrandId { get; set; }

        public Guid? VehicleTypeId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> BrandList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> VehicleTypeList { get; set; }
    }
}
