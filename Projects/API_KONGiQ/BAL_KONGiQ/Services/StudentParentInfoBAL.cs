/*---------------------------------------------------------------------------------------------
Who                                     When                               What 
-----------------------------------------------------------------------------------------------
Yoseph Asir                  	        24-Feb-2025             		   Initial
-----------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public class StudentParentInfoBAL : IStudentParentInfoBAL
    {
        private StudentParentInfoDAL _studentParentInfoDAL;
        public StudentParentInfoBAL()
        {
            _studentParentInfoDAL = new StudentParentInfoDAL();
        }

        #region GetMyTrustedDevice Start

        public Tuple<string, IEnumerable<DtoGetTrustedDeviceOutModel>> GetMyTrustedDevice(DtoBaseInModel dtoBaseInModel, string deviceToken)
        {
            try
            {
                return _studentParentInfoDAL.GetMyTrustedDevice(dtoBaseInModel, deviceToken);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion

        #region DeleteTrustedDevice Start

        public string DeleteTrustedDevice(DtoDeleteTrustedDeviceInModel dtoDeleteTrustedDeviceInModel)
        {
            try
            {
                return _studentParentInfoDAL.DeleteTrustedDevice(dtoDeleteTrustedDeviceInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteTrustedDeviceInModel.Token);
                return null;
            }

        }

        #endregion

        #region MngMyContactInfo
        public Tuple<string, string> MngMyContactInfo(DtoMngMyContactInfoInModel dtoMngMyContactInfoInModel)
        {
            try
            {
                return _studentParentInfoDAL.MngMyContactInfo(dtoMngMyContactInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngMyContactInfoInModel.Token);
                return null;
            }
        }
        #endregion

        #region ValMyTFACode
        public Tuple<string, string> ValMyTFACode(DtoValMyTFACodeInModel dtoValMyTFACodeInModel)
        {
            try
            {
                return _studentParentInfoDAL.ValMyTFACode(dtoValMyTFACodeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoValMyTFACodeInModel.Token);
                return null;
            }
        }
        #endregion

        #region SetStudent
        public string SetStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                return _studentParentInfoDAL.SetStudent(dtoSetStudentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetParentStudentGuardian Start

        public Tuple<string, IEnumerable<DtoGetParentStudentGuardianOutModel>> GetParentStudentGuardian(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _studentParentInfoDAL.GetParentStudentGuardian(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        #endregion  End

        #region SetGrpStudent
        public string SetGrpStudent(DtoSetStudentInModel dtoSetStudentInModel)
        {
            try
            {
                return _studentParentInfoDAL.SetGrpStudent(dtoSetStudentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetStudentInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
