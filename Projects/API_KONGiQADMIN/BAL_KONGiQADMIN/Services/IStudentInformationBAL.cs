using DAL_KONGiQADMIN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
   public interface IStudentInformationBAL
    {
        Tuple<string, IEnumerable<DtoGetStuSportPosOutModel>> GetStudentSportPosition(DtoGetStuSportPosInModel dtoGetStuSportPosInModel);
        Tuple<string, DtoGetAthleteInfoOutModel> GetAthleteInfo(DtoGetAthleteInfoInModel dtoGetAthleteInfoInModel);
        Tuple<string, DtoGetUOMOutModel> GetUOM(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetFileAttachmentsOutModel>> GetFileAttachments(DtoGetFileAttachmentsInModel dtoGetFileAttachmentsInModel);
        Tuple<string, IEnumerable<DtoGetMedAlertsOutModel>> GetMedicalAlerts(DtoGetMedAlertsInModel dtoGetMedAlertsInModel);
        string UnlockUser(DtoUnlockUserInModel dtoUnlockUserInModel);
        Tuple<string, IEnumerable<DtoGetStrTrainingsOutModel>> GetStrTrainings(DtoGetStrTrainingsInModel dtoGetStrTrainingsInModel);
        Tuple<string, IEnumerable<DtoGetWgtHistGraphOutModel>> GetWgtHistGraph(DtoGetWgtHistGraphInModel dtoGetWgtHistGraphInModel);
        Tuple<string, IEnumerable<DtoGetStrHistGraphOutModel>> GetStrHistGraph(DtoGetStrHistGraphInModel dtoGetStrHistGraphInModel);
        string MngUpdateCovidSurFlag(DtoMngUpdateCovidSurFlagInModel dtoMngUpdateCovidSurFlagInModel);
        string MngAthleteInfo(DtoMngAthleteInfoInModel dtoMngAthleteInfoInModel);
        string MngContactInfo(DtoMngContactInfoInModel dtoMngContactInfoInModel);

        #region GetAllergyTypes Start

        Tuple<string, IEnumerable<DtoGetAllergyTypesOutModel>> GetAllergyTypes(DtoBaseInModel dtoBaseInModel);

        #endregion

        #region GetEditAlerts Start

        Tuple<string, DtoGetEditAlertsOutModel> GetEditAlerts(DtoGetEditAlertsInModel dtoGetEditAlertsInModel);

        #endregion

        string SendPortalUserInvite(DtoSendPortalUserInviteInModel dtoSendPortalUserInviteInModel);

        Tuple<string, IEnumerable<DtoGetStudentListOutModel>> GetStudentList(DtoGetStudentListInModel dtoGetStudentListInModel);

    }
}

