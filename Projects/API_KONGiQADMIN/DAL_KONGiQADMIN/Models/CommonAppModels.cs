/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         09-Apr-2025              		    Initialls
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoCanUserAccessMenuInModel : DtoBaseInModel
    {
        [StringLength(60)]
        public string? ActionName { get; set; }
        [Required]
        [StringLength(10)]
        public string? ApplicationName { get; set; }
        [Required]
        [StringLength(60)]
        public string? ControllerName { get; set; }
    }
    public class DtoGetGroupsOutModel
    {
        [StringLength(40)]
        public string? Name { get; set; }

        [StringLength(10)]
        public string? GrpNum { get; set; }

        [IDORStrLength]
        [Description("ENC")]
        public string? GrpID { get; set; }

    }
    public class DtoSetGroupInModel : DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? GrpID { get; set; }
    }
    public class DtoGetSessionValueInModel : DtoBaseInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
    }
    public class DtoSetSessionValueInModel : DtoBaseInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [Required]
        [StringLength(500)]
        public string? SessionValue { get; set; }
    }

    public class DtoSetSessionValueListInModel : DtoBaseInModel
    {
        public List<DtoSetSessionValuesInModel>? dtoSetSessionValueInModel { get; set; }

    }
    public class DtoSetSessionValuesInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [StringLength(500)]
        public string? SessionValue { get; set; }
    }

    public class DtoSetSessionValueForListInModel : DtoBaseInModel
    {
        public List<DtoSetSessionValuesListInModel>? dtoSetSessionValuesListInModel { get; set; }

    }

    public class DtoSetSessionValuesListInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [StringLength(500)]
        public string? SessionValue { get; set; }
        [Required]
        [StringLength(1)]
        public string? Decrypt { get; set; }
    }

    public class DtoGetSportsOutModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(60)]
        public string? SportDsc { get; set; }

        [StringLength(50)]
        public string? CssClass { get; set; }
    }
    public class DtoGetSportPositionsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetSportPositionsOutModel
    {
        [IDORStrLength]
        public string? SportPosID { get; set; }

        [StringLength(60)]
        public string? SportDesc { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }
    }

    public class DtoGetStatesOutModel
    {

        [IDORStrLength]
        public string? PayrollStateID { get; set; }

        [StringLength(40)]
        public string? StateName { get; set; }

        [StringLength(2)]
        public string? StateCode { get; set; }

    }
    public class DtoGetStuClassInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
        [StringLength(20)]
        public string? ClassType { get; set; }
    }
    public class DtoGetStuClassOutModel
    {
        [IDORStrLength]
        public string? StuClassID { get; set; }

        [StringLength(60)]
        public string? ClassDsc { get; set; }
    }

}