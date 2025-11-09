using DAL_KONGiQADMIN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
    public interface ITreatmentBAL
    {
        Tuple<string, IEnumerable<DtoGetInjuryIncidentsOutModel>> GetInjuryIncidents(DtoGetInjuryIncidentsInModel dtoGetInjuryIncidentsInModel);
        Tuple<string, IEnumerable<DtoGetTreatmentsOutModel>> GetTreatments(DtoGetTreatmentsInModel dtoGetTreatmentsInModel);
        Tuple<string, IEnumerable<DtoGetAthleticTrainersOutModel>> GetAthleticTrainers(DtoGetAthleticTrainersInModel dtoGetAthleticTrainersInModel);
        Tuple<string,string> MngTreatmentHdrs(DtoMngTreatmentHdrsInModel dtoMngTreatmentHdrsInModel);
        string MngTreatmentDtls(DtoMngTreatmentDtlsInModel dtoMngTreatmentDtlsInModel);
        Tuple<string, IEnumerable<DtoGetPrevTreatmentCheckInOutModel>> GetPrevTreatmentCheckIn(DtoGetPrevTreatmentCheckInModel dtoGetPrevTreatmentCheckInModel);
        string MngStuTreatmentCheckIn(DtoMngStuTreatmentCheckInInModel dtoMngStuTreatmentCheckInInModel, string ipAddress);
        Tuple<string,DtoDecryptTrmtIDOutModel> GetDecryptTreatmentID(DtoDecryptTrmtIDInModel dtoDecryptTrmtIDInModel);
    }
}
