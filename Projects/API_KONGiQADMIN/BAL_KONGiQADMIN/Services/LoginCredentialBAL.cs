/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             18-Feb-2025                       Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
    public class LoginCredentialBAL : ILoginCredentialBAL
    {
        private LoginCredentialDAL _loginCredentialDAL;

        public LoginCredentialBAL()
        {
            _loginCredentialDAL = new LoginCredentialDAL();
        }
        public string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
            string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string SelfRegBaseURL, string deviceType, string pwdpvtkey)
        {
            try
            {
                return _loginCredentialDAL.SendForgotUserIDPassword(dtoSendForgotUserIDPasswordInModel,
                            ipAddress, sourceAppName, aspSessionID, browserID, userAgent, SelfRegBaseURL, deviceType, pwdpvtkey);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #region login credential for mobile app
        public Tuple<string, string, DtoGetMyForgotUserIDPasswordOutModel> ForgotUserIDPassword(DtoGetMyForgotUserIDPasswordInModel dtoGetMyForgotUserIDPasswordInModel,
            string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string deviceType, string pwdpvtkey, string pIIEncLoginCredKey)
        {
            try
            {
                return _loginCredentialDAL.ForgotUserIDPassword(dtoGetMyForgotUserIDPasswordInModel,
                      ipAddress, sourceAppName, aspSessionID, browserID, userAgent, deviceType, pwdpvtkey, pIIEncLoginCredKey);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Tuple<string, DtoGetValTFACodeOutModel> GetValidateTFACode(DtoGetValTFACodeInModel dtoGetValTFACodeInModel, string pIIEncLoginCredKey)
        {
            try
            {
                return _loginCredentialDAL.GetValidateTFACode(dtoGetValTFACodeInModel, pIIEncLoginCredKey);
            }
            catch (Exception ex)
            {
                return null; 
            }
        }

        public string ChangeMyPwd(DtoGetChangePwdInModel dtoGetChangePwdInModel, string pIIEncLoginCredKey)
        {
            try
            {
                return _loginCredentialDAL.ChangeMyPwd(dtoGetChangePwdInModel, pIIEncLoginCredKey);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
    #endregion
}

