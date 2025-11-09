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
    public class DtoLoginInModel
    {
        [INPQStringLength(40)]
        [AntiXssText]
        public string? Username { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? Password { get; set; }

        [StringLength(300)]
        public string? BrowPubKey { get; set; }
    }

    public class DtoLoginResponseModel
    {
        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(500)]
        public string? EncryptKey { get; set; }

        [Required]
        [StringLength(1)]
        public string? TFAInfoFound { get; set; }

        [StringLength(40)]
        public string? IPAddress { get; set; }
    }


    public class DtoLoginOutModel
    {

        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [StringLength(4000)]
        public string? Token { get; set; }

        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(1)]
        public string? TFAInfoFound { get; set; }

        [StringLength(300)]
        public string? ApiPubKey { get; set; }

        [StringLength(40)]
        public string? IPAddress { get; set; }
    }

    public class DtoRefreshTokenInModel
    {
        [INPQRequired]
        [INPQStringLength(4000)]
        public string? Token { get; set; }

        [INPQRequired]
        [IDORStrLength]
        public string? PortSessionID { get; set; }
    }

    public class DtoLogoutInModel
    {
        [INPQRequired]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [INPQRequired]
        [INPQStringLength(4000)]
        public string? Token { get; set; }
    }

    public class DtoBaseInModel
    {
        [INPQRequired]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [INPQRequired]
        [INPQStringLength(4000)]
        public string? Token { get; set; }
    }

    public class DtoAppDataOutModel
    {
        [StringLength(60)]
        public string? AppName { get; set; }

        [StringLength(4000)]
        public string? AppData { get; set; }
    }

    public class DtoGetSystemAvailabilityOutModel
    {
        [StringLength(4000)]
        public string? Message { get; set; }
    }
}
