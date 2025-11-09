using DAL_KONGiQ.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{
    public class DtoGetEmergencyInfoOutModel 
    {
        [IDORStrLength]
        public string? StuEmerContactID { get; set; }
        [StringLength(200)]
        public string? ContactName { get; set; }
        [StringLength(40)]
        public string? ContactRelation { get; set; }
        [StringLength(100)]
        public string? HomePhone { get; set; }
        [StringLength(100)]
        public string? CellPhone { get; set; }
        [StringLength(100)]
        public string? WorkPhone { get; set; }
    }

    public class DtoMngEmergencyInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuEmerContactID { get; set; }
        [INPQStringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }
        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "40")]
        public string? ContactName { get; set; }
        [INPQStringLength(40)]
        [AntiXssText]
        public string? ContactRelation { get; set; }
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "20")]
        public string? CellPhone { get; set; }
    }
}
