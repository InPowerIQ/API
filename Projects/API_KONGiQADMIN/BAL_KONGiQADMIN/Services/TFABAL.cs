/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             18-Feb-2025                       Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
    public class TFABAL : ITFABAL
    {
        private TFADAL _tfaDAL;

        public TFABAL()
        {
            _tfaDAL = new TFADAL();
        }

        public Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>> GetTFADeliveryDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _tfaDAL.GetTFADeliveryDetails(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFASendAccessCodeOutModel> SendTFAAccessCode(DtoTFASendAccessCodeInModel dtoTFASendAccessCodeInModel)
        {
            try
            {
                return _tfaDAL.SendTFAAccessCode(dtoTFASendAccessCodeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFASendAccessCodeInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFAAccessCode(DtoTFAVerifySendAccessCodeInModel dtoTFAVerifySendAccessCodeInModel,
            string deviceToken, string deviceType, string pwdpvtkey)
        {
            try
            {
                return _tfaDAL.VerifyTFAAccessCode(dtoTFAVerifySendAccessCodeInModel, deviceToken, deviceType, pwdpvtkey);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifySendAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFATrustDevice(DtoTFATrustDeviceInModel dtoTFATrustDeviceInModel, string deviceToken)
        {
            try
            {
                return _tfaDAL.VerifyTFATrustDevice(dtoTFATrustDeviceInModel, deviceToken);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFATrustDeviceInModel.Token);
                return null;
            }
        }
    }
}
