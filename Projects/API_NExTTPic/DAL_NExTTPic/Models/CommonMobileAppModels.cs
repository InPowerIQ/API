/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                   	            07-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_NExTTPic.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_NExTTPic.Models
{
    #region GetVersionNumber Start

    public class DtoGetVersionNumberInModel
    {
        [InpqRequired]
        [InpqStringLength(60)]
        [AntiXssText]
        public string? DeviceOS { get; set; }    
    }

    public class DtoGetVersionNumberOutModel
    {

        [StringLength(4000)]
        public string? LatestStoreSequenceNumber { get; set; }                
        
        [StringLength(4000)]
        public string? MandateFlag { get; set; }

        [StringLength(4000)]
        public string? TargetImageByteSize { get; set; }

        [StringLength(4000)]
        public string? ActualImageQuality { get; set; }

        [StringLength(4000)]
        public string? ImageCompressionFlag { get; set; }

    }

    #endregion GetVersionNumber  End

    #region InsMobileErrorLogVals Start

    public class DtoInsMobileErrorBeforeLoginInModel
    {

        [InpqStringLength(60)]
        [AntiXssText]
        public string? ApiName { get; set; }

        [InpqStringLength(60)]
        [AntiXssText]
        public string? ControllerName { get; set; }

        [InpqStringLength(60)]
        [AntiXssText]
        public string? MethodName { get; set; }

        [InpqStringLength(4000)]
        [AntiXssText]
        public string? ErrorMessage { get; set; }

        [InpqStringLength(60)]
        [AntiXssText]
        public string? AppName { get; set; }
    }   

    #endregion InsMobileErrorLogVals   
    public class DtoGetSystemAvailabilityOutModel
    {
        [StringLength(4000)]
        public string? Message { get; set; }
    }
   
    public class DtoMngSaveImagesInModel
    {

        [InpqStringLength(100)]
        [AntiXssText]
        public string? StudentName { get; set; }

        [InpqStringLength(100)]
        [AntiXssText]
        public string? SchoolName { get; set; }

        [InpqStringLength(100)]
        [AntiXssText]
        public string? StudentID { get; set; }

        [InpqStringLength(20)]
        [AntiXssText]
        public string? ImageType { get; set; }
        [InpqStringLength(20)]
        [AntiXssText]
        public string? Numbers { get; set; }

        [InpqStringLength(int.MaxValue)]     
        public string? FrontImage { get; set; }

        [InpqStringLength(int.MaxValue)]   
        public string? BackImage { get; set; }

        [InpqStringLength(4000)]
        [AntiXssText]
        public string? DeviceInfo { get; set; }
    }
}
