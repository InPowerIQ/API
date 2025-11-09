/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             18-Feb-2025                        Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Models;

namespace BAL_KONGiQADMIN.Services
{
    public interface ILoginCredentialBAL
    {
        string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
           string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string SelfRegBaseURL, string deviceType, string pwdpvtkey);

        #region login credential for mobile app
        Tuple<string, string, DtoGetMyForgotUserIDPasswordOutModel> ForgotUserIDPassword(DtoGetMyForgotUserIDPasswordInModel dtoGetMyForgotUserIDPasswordInModel,
            string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string deviceType, string pwdpvtkey,string pIIEncLoginCredKey);
        public Tuple<string, DtoGetValTFACodeOutModel> GetValidateTFACode(DtoGetValTFACodeInModel dtoGetValTFACodeInModel, string pIIEncLoginCredKey);
        string ChangeMyPwd(DtoGetChangePwdInModel dtoGetChangePwdInModel, string pIIEncLoginCredKey);
        #endregion

    }
}
