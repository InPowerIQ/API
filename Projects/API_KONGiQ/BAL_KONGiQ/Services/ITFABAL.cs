/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             07-Feb-2025                       Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface ITFABAL
    {
        Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>> GetTFADeliveryDetails(DtoBaseInModel dtoBaseInModel);
        Tuple<string, DtoTFASendAccessCodeOutModel> SendTFAAccessCode(DtoTFASendAccessCodeInModel dtoTFASendAccessCodeInModel);
        Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFAAccessCode(DtoTFAVerifySendAccessCodeInModel dtoTFAVerifySendAccessCodeModel,
           string deviceToken, string deviceType, string pwdpvtkey);
        Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFATrustDevice(DtoTFATrustDeviceInModel dtoTFATrustDeviceInModel, string deviceToken);
    }
}
