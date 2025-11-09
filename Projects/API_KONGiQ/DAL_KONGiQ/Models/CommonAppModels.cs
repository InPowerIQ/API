/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         19-Feb-2025              		    Initial - DtoSetGroupInModel , DtoGetGroupsOutModel , DtoGetSessionValueInModel,
                                                                        DtoSetSessionValueInModel , DtoSetSessionValueForListInModel ,DtoSetSessionValuesListInModel
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Helpers;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQ.Models
{
    public class DtoSetGroupInModel : DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? GrpID { get; set; }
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
}
