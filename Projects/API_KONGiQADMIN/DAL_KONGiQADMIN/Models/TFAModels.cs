/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoTFAVerifySendAccessCodeInModel : DtoBaseInModel
    {

        [INPQRequired]
        [IDORStrLength]
        public string? AccessCodeID { get; set; }

        [INPQStringLength(6)]
        [RegularExpression(@"^.{6,}$", ErrorMessage = "Invalid access code")]
        [INPQRequired(ErrorMessage = "Enter access code")]
        [AntiXssText]
        public string? AccessCode { get; set; }

        [INPQStringLength(1)]
        public string? TrustDeviceFlag { get; set; }

        [INPQStringLength(100)]
        [AntiXssText]
        public string? UserName { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? BrowserDet { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? DeviceModel { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? DeviceName { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? AppVersion { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? DeviceOS { get; set; }
    }


    public class DtoTFADeliveryDetailsOutModel
    {
        [StringLength(1000)]
        [AntiXssText]
        public string? MaskedContact { get; set; }

        [StringLength(100)]
        [AntiXssText]
        public string? ContactType { get; set; }

        [IDORStrLength]
        public string? ContactInfoID { get; set; }
    }

    public class DtoTFASendAccessCodeInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? ContactInfoID { get; set; }

        [INPQStringLength(1)]
        [Flag]
        public string? ResendFlag { get; set; }
    }

    public class DtoTFASendAccessCodeOutModel
    {
        [IDORStrLength]
        public string? AccessCodeID { get; set; }

        [StringLength(2000)]
        public string? DisplayInformation { get; set; }

        [StringLength(1000)]
        public string? ErrorMessage { get; set; }
    }

    public class DtoTFAVerifyAccessCodeOutModel
    {
        [INPQRequired]
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        [IDORStrLength]
        public string? ContactInfoID { get; set; }
    }
    public class DtoTFATrustDeviceInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? ContactInfoId { get; set; }
    }
    public class DtoTFAVerifyTrustDeviceInModel : DtoBaseInModel
    {
        [INPQStringLength(4000)]
        public string? CookieTokenValue { get; set; }
    }
    public class DtoTFADeviceVerifyOutModel
    {
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        [StringLength(4000)]
        public string? CookieToken { get; set; }
    }
}