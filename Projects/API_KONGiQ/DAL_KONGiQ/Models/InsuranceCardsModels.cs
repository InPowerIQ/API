using DAL_KONGiQ.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{   
    public class DtoGetStuInsCardDetailsOutModel
    {
        [StringLength(100)]
        public string? InsuranceCarrierDesc { get; set; }
        [StringLength(100)]
        public string? SubscriberName { get; set; }
        [StringLength(100)]
        public string? InsuranceCategory { get; set; }
        [StringLength(100)]
        public string? PolicyNumber { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? EffDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? ExpDate { get; set; }
        [StringLength(100)]
        public string? FrontAttID { get; set; }
        [StringLength(100)]
        public string? BackAttID { get; set; }

    }
    public class DtoGetNexttDocScanDetailsOutModel
    {
        [IDORStrLength]
        public string? NexttDocScanID { get; set; }
        [StringLength(100)]
        public string? StudentName { get; set; }
        [StringLength(100)]
        public string? SchoolName { get; set; }

    }
    public class DtoGetInsuranceDetailsOutModel
    {
        public List<DtoGetStuInsCardDetailsOutModel> dtoGetStuInsCardDetailsOutModel { get; set; }
        public List<DtoGetNexttDocScanDetailsOutModel> dtoGetNexttDocScanDetailsOutModel { get; set; }
    }

    public class DtoGetNexttDocScanImageInModel : DtoBaseInModel  {
        [IDORStrLength]
        public string? NexttDocScanID { get; set; }
    }
    public class DtoGetNexttDocScanImageOutModel
    {
        [StringLength(int.MaxValue)]
        public string? IDCardFront { get; set; }
        [StringLength(int.MaxValue)]
        public string? IDCardBack { get; set; }
    }

    public class DtoMngNexttDocScanImageInModel : DtoBaseInModel
    {
        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "128")]
        public string? StudentName { get; set; }
        [INPQStringLength(40)]
        public string? SchoolName { get; set; }
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? StudentID { get; set; }
        [INPQStringLength(20)]
        public string? ImageType { get; set; }

        [StringLength(int.MaxValue)]
        public string? FrontImage { get; set; }

        [StringLength(int.MaxValue)]
        public string? BackImage { get; set; }
        [INPQStringLength(4000)]
        [AntiXssText]
        public string? ImageDetails { get; set; }

    }
}
