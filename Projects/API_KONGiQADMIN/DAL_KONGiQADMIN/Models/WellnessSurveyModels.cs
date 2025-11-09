using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DAL_KONGiQADMIN.Helpers;

namespace DAL_KONGiQADMIN.Models
{
    #region GetSurveyResponse
    public class DtoGetSurveyResponseOutModel
    {
        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [StringLength(256)]
        public string? SurveyDesc { get; set; }

        [StringLength(50)]
        public string? MsgFrom { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [StringLength(1)]
        public string? NotifyReadOrder { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FillingDate { get; set; }

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SurveyDate { get; set; }
    }

    #endregion

    #region GetActiveCamp

    public class DtoGetActiveCampOutModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }

        [IDORStrLength]
        public string? WrkTimeZoneID { get; set; }

        [StringLength(256)]
        public string? ActiveCampDesc { get; set; }
    }

    #endregion

    #region GetSurveyStatus

    public class DtoGetSurveyStatusInModel: DtoBaseInModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }

        [INPQStringLength(20)]
        public string? SurveyStatus { get; set; }
    }

    public class DtoGetSurveyStatusOutModel
    {
        [StringLength(200)]
        public string? PtyName { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }
    }

    #endregion

    #region GetSurveyResponseDetails

    public class DtoGetSurveyResponseDetailsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [IDORStrLength]
        public string? MsgTxnID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SurveyDate { get; set; }
    }

    public class DtoGetSurveyResponseDetailsOutModel 
    {
        [StringLength(128)]
        public string? StudentName { get; set; }

        [StringLength(256)]
        public string? SurveyName { get; set; }

        [IDORStrLength]
        public string? StudentId { get; set; }

        [StringLength(60)]
        public string? SportName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfFilling { get; set; }

        [StringLength(4000)]
        public string? QuestionText { get; set; }

        [StringLength(int.MaxValue)]
        public string? AnswerText { get; set; }
    }

    #endregion


    

}
