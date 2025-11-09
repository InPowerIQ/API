/*---------------------------------------------------------------------------------------------
Who                                     When                               What 
-----------------------------------------------------------------------------------------------
Yoseph Asir                  	        24-Feb-2025             		   Initial
-----------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface IStudentParentInfoBAL
    {
        #region GetMyTrustedDevice Start
        Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>> GetMyTrustedDevice(DtoBaseInModel dtoBaseInModel, string deviceToken);
        #endregion

        #region DeleteTrustedDevice Start
        public string DeleteTrustedDevice(DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel);
        #endregion

        #region MngMyContactInfo
        public Tuple<string, string> MngMyContactInfo(DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel);
        #endregion

        #region ValMyTFACode
        public Tuple<string, string> ValMyTFACode(DtoValMyTFACodeInModel dtoValMyTFACodeInModel);
        #endregion

        string SetStudent(DtoSetStudentInModel dtoSetStudentInModel);

        Tuple<string, IEnumerable<DtoGetParentStudentGuardianOutModel>> GetParentStudentGuardian(DtoBaseInModel dtoBaseInModel);

        string SetGrpStudent(DtoSetStudentInModel dtoSetStudentInModel);
    }
}
