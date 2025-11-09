using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;

namespace BAL_KONGiQADMIN.Services
{
    public class TreatmentBAL : ITreatmentBAL
    {
        private TreatmentDAL _treatmentDAL;
        public TreatmentBAL()
        {
            _treatmentDAL = new TreatmentDAL();
        }

        #region GetInjuryIncidents
        public Tuple<string, IEnumerable<DtoGetInjuryIncidentsOutModel>> GetInjuryIncidents(DtoGetInjuryIncidentsInModel dtoGetInjuryIncidentsInModel)
        {
            try
            {
                return _treatmentDAL.GetInjuryIncidents(dtoGetInjuryIncidentsInModel);
            }
            catch(Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuryIncidentsInModel.Token);
                return null;
            }
        }
        #endregion GetInjuryIncidents

        #region GetTreatments
        public Tuple<string, IEnumerable<DtoGetTreatmentsOutModel>> GetTreatments(DtoGetTreatmentsInModel dtoGetTreatmentsInModel)
        {
            try
            {
                return _treatmentDAL.GetTreatments(dtoGetTreatmentsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTreatmentsInModel.Token);
                return null;
            }
        }
        #endregion GetTreatments

        #region GetAthleticTrainers
        public Tuple<string, IEnumerable<DtoGetAthleticTrainersOutModel>> GetAthleticTrainers(DtoGetAthleticTrainersInModel dtoGetAthleticTrainersInModel)
        {
            try
            {
                return _treatmentDAL.GetAthleticTrainers(dtoGetAthleticTrainersInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainersInModel.Token);
                return null;
            }
        }
        #endregion GetAthleticTrainers

        #region MngTreatmentHdrs
        public Tuple<string, string> MngTreatmentHdrs(DtoMngTreatmentHdrsInModel dtoMngTreatmentHdrsInModel)
        {
            try
            {
                return _treatmentDAL.MngTreatmentHdrs(dtoMngTreatmentHdrsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentHdrsInModel.Token);
                return null;
            }
        }
        #endregion MngTreatmentHdrs

        #region MngTreatmentDtls
        public string MngTreatmentDtls(DtoMngTreatmentDtlsInModel dtoMngTreatmentDtlsInModel)
        {
            try
            {
                return _treatmentDAL.MngTreatmentDtls(dtoMngTreatmentDtlsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentDtlsInModel.Token);
                return null;
            }
        }
        #endregion MngTreatmentDtls

        #region GetPrevTreatmentCheckIn Start

        public Tuple<string, IEnumerable<DtoGetPrevTreatmentCheckInOutModel>> GetPrevTreatmentCheckIn(DtoGetPrevTreatmentCheckInModel dtoGetPrevTreatmentCheckInModel)
        {
            try
            {
                return _treatmentDAL.GetPrevTreatmentCheckIn(dtoGetPrevTreatmentCheckInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPrevTreatmentCheckInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngStuTreatmentCheckIn Start

        public string MngStuTreatmentCheckIn(DtoMngStuTreatmentCheckInInModel dtoMngStuTreatmentCheckInInModel, string ipAddress)
        {
            try
            {
                return _treatmentDAL.MngStuTreatmentCheckIn(dtoMngStuTreatmentCheckInInModel, ipAddress);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngStuTreatmentCheckInInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetDecryptTreatmentID
        public Tuple<string, DtoDecryptTrmtIDOutModel> GetDecryptTreatmentID(DtoDecryptTrmtIDInModel dtoDecryptTrmtIDInModel)
        {
            try
            {
                return _treatmentDAL.GetDecryptTreatmentID(dtoDecryptTrmtIDInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDecryptTrmtIDInModel.Token);
                return null;
            }
        }
        #endregion GetDecryptTreatmentID
    }
}
