/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DAL_KONGiQADMIN.Helpers;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoSendForgotUserIDPasswordInModel
    {
        [INPQStringLength(20)]
        public string? InviteType { get; set; }

        [INPQStringLength(200)]
        public string? UserID { get; set; }

        [INPQStringLength(200)]
        public string? ContactType { get; set; }

        [INPQStringLength(200)]
        public string? ContactInfo { get; set; }

        [INPQStringLength(200)]
        public string? BirthDate { get; set; }

        [INPQStringLength(200)]
        public string? UrlExpDateTimeZone { get; set; }

        [INPQStringLength(200)]
        public string? RequestingUrl { get; set; }

    }

    #region login credential for mobile app
    public class DtoGetMyForgotUserIDPasswordInModel
    {
        [INPQStringLength(25)]
        public string? ForgotType { get; set; }
        
        [INPQStringLength(200)]
        public string? Username { get; set; }

        [INPQStringLength(256)]
        public string? ContactInfo { get; set; }

        [INPQStringLength(200)]
        public string? BirthDate { get; set; }

        [INPQStringLength(1)]
        [Flag]
        public string? ResendFlag { get; set; }

    }

    public class DtoGetMyForgotUserIDPasswordOutModel
    {
        [StringLength(200)]
        public string? TfaAccCodeID { get; set; }

        [StringLength(500)]
        public string? DisplayInfo { get; set; }

    }

    public class DtoGetValTFACodeInModel
    {
        [INPQStringLength(200)]
        public string? TfaAccCodeID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? AccessCode { get; set; }
    }
    public class DtoGetValTFACodeOutModel
    {
        [StringLength(200)]
        public string? PortUserID { get; set; }

        [StringLength(200)]
        public string? UserName { get; set; }
    }

    public class DtoGetChangePwdInModel
    {
        [INPQStringLength(200)]
        public string? PortUserID { get; set; }

        [INPQStringLength(200)]
        public string? Password { get; set; }
    }
    #endregion
}
