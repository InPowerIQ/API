/* ----------------------------------------------------------------------------------------------------------------------------------------------------------
Who                             When                            What
------------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                        09-Apr-2025                     Initial
------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoSearchStudentInModel : DtoBaseInModel
    {
        [StringLength(10)]
        [AntiXssText]
        public string? StuStatus { get; set; }

        [StringLength(20)]
        [AntiXssText]
        public string? AdditionalActionType { get; set; }

    }
    public class DtoSearchStudentOutModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? GrpInsID { get; set; }
        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(60)]
        public string? StudentID { get; set; }
        [StringLength(80)]
        public string? SportsDesc { get; set; }
        
        [StringLength(80)]
        public string? CSSClass { get; set; }

        [StringLength(98)]
        public string? StudentName { get; set; }

        [StringLength(1)]
        public string? SelectedFlag { get; set; }

    }
    
}
