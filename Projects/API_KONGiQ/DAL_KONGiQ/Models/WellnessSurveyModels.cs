/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 27-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQ.Models
{
    #region GetWellnessForms

    public class DtoGetWellnessFormsOutModel
    {

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [StringLength(256)]
        public string? CampDesc { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SurveyDate { get; set; }

        [IDORStrLength]
        public string? CustFormID { get; set; }

        [StringLength(20)]
        public string? FormType { get; set; }

        [IDORStrLength]
        public string? WelSurID { get; set; }

    }

    #endregion

    #region GetWellnessSurveyForm
    public class DtoGetWellnessSurveyFormInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? CampaignID { get; set; }

        [IDORStrLength]
        public string? CustFormID { get; set; }

    }

    public class DtoGetWellnessSurveyOutModel
    {
        [IDORStrLength]
        public string? CustFormQuesID { get; set; }

        [StringLength(4000)]
        public string? QuestionText { get; set; }

        [StringLength(4000)]
        public string? QuestionNumber { get; set; }

        [StringLength(4000)]
        public string? AnswerType { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Decimals { get; set; }

        [StringLength(1)]
        public string? PanelReqFlag { get; set; }

        [StringLength(1)]
        public string? GatherDetailAnsFlag { get; set; }

        [IDORStrLength]
        public string? CustFormSecID { get; set; }

        [StringLength(255)]
        public string? SectionText { get; set; }

        [IDORStrLength]
        public string? CustFormID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? QuesLength { get; set; }

        [IDORStrLength]
        public string? CustFormPanelID { get; set; }

        [StringLength(1)]
        public string? RequriedFlag { get; set; }

        [StringLength(1)]
        public string? GatherDetailAnsReqFlag { get; set; }

        [StringLength(1)]
        public string? LeaveLineBeforeFlag { get; set; }

        [StringLength(4000)]
        public string? SectionHintText { get; set; }

        [StringLength(4000)]
        public string? HelpText { get; set; }

        [StringLength(4000)]
        public string? HintText { get; set; }

        [StringLength(120)]
        public string? ValidationRangeFrom { get; set; }

        [StringLength(120)]
        public string? ValidationRangeTo { get; set; }

        [IDORStrLength]
        public string? CustFormAnsID { get; set; }

        [StringLength(int.MaxValue)]
        public string? AnswerText { get; set; }

        [StringLength(4000)]
        public string? DetailedAnswerText { get; set; }

        [IDORStrLength]
        public string? SelPotAnsID { get; set; }
    }

    public class DtoGetWellnessSurveyPotentialAnswerOutModel
    {
        [IDORStrLength]
        public string? CustPotAnsID { get; set; }

        [StringLength(255)]
        public string? CustPotAnsDesc { get; set; }

        [IDORStrLength]
        public string? CustPotQuesID { get; set; }

        [StringLength(1)]
        public string? GatherDetailAnsReqFlag { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? MaxLength { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? DisplaySeq { get; set; }
    }

    public class DtoGetWellnessSurveyFormOutModel
    {
        public List<DtoGetWellnessSurveyOutModel> dtoGetWellnessSurveyOutModel { get; set; }
        public List<DtoGetWellnessSurveyPotentialAnswerOutModel> dtoGetWellnessSurveyPotentialAnswerOutModel { get; set; }
    }
    #endregion

    #region GetWellnessErrorList

    public class DtoGetWellnessErrorListInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? WelSurID { get; set; }
    }

    public class DtoGetWellnessErrorListOutModel
    {

        [StringLength(4000)]
        public string? Section { get; set; }

        [StringLength(4000)]
        public string? QuestionText { get; set; }

        [StringLength(120)]
        public string? ValidRangeFrom { get; set; }

        [StringLength(120)]
        public string? ValidRangeTo { get; set; }

        [StringLength(4000)]
        public string? ValidRes { get; set; }

        [IDORStrLength]
        public string? CustFormQuesID { get; set; }

        [StringLength(10)]
        public string? QuestionNumber { get; set; }

    }

    #endregion

    #region ManageWellnessSurvey
    public class DtoManageWellnessSurveyInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? WelSurID { get; set; }

        [INPQStringLength(30)]
        public string? Mode { get; set; }

        public List<DtoMngWellCustFormInModel> dtoMngWellCustFormInModel { get; set; }
    }

    [OracleCustomTypeMapping("ecs.STU_WELL_CUST_FORM_TAB_TYPE")]
    public class DtoWellCustFormInModelList : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoWellCustFormInModel[] objSendInvite;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objSendInvite);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objSendInvite = (DtoWellCustFormInModel[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoWellCustFormInModelList();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoWellCustFormInModel[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoWellCustFormInModelList Null
        {
            get
            {
                DtoWellCustFormInModelList obj = new DtoWellCustFormInModelList();
                obj.ObjectIsNull = true;
                return obj;
            }
        }

    }

    [OracleCustomTypeMapping("ecs.STU_WELL_CUST_FORM_REC_TYPE")]
    public class DtoWellCustFormInModel : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;

        [OracleObjectMapping("CUST_FORM_QUES_ID")]
        public Int64? CustFormQuesID { get; set; }

        [OracleObjectMapping("CUST_FORM_ANS_ID")]
        public Int64? CustFormAnsID { get; set; }

        [OracleObjectMapping("ANSWER_TEXT")]
        public string? AnswerText { get; set; }

        [OracleObjectMapping("ANSWER_TYPE")]
        public string? AnswerType { get; set; }

        [OracleObjectMapping("DETAILED_ANSWER_TEXT")]
        public string? DetailedAnswerText { get; set; }

        [OracleObjectMapping("POTENTIAL_ANSWER_ID")]
        public Int64? PotentialAnswerID { get; set; }

        [OracleObjectMapping("CUST_SEL_ANSWER")]
        public string? CustSelAnswer { get; set; }



        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, "CUST_FORM_QUES_ID", CustFormQuesID);
            OracleUdt.SetValue(con, udt, "CUST_FORM_ANS_ID", CustFormAnsID);
            OracleUdt.SetValue(con, udt, "ANSWER_TEXT", AnswerText);
            OracleUdt.SetValue(con, udt, "ANSWER_TYPE", AnswerType);
            OracleUdt.SetValue(con, udt, "DETAILED_ANSWER_TEXT", DetailedAnswerText);
            OracleUdt.SetValue(con, udt, "POTENTIAL_ANSWER_ID", PotentialAnswerID);
            OracleUdt.SetValue(con, udt, "CUST_SEL_ANSWER", CustSelAnswer);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            CustFormQuesID = (Int64?)OracleUdt.GetValue(con, udt, "CUST_FORM_QUES_ID");
            CustFormAnsID = (Int64?)OracleUdt.GetValue(con, udt, "CUST_FORM_ANS_ID");
            AnswerText = (string?)OracleUdt.GetValue(con, udt, "ANSWER_TEXT");
            AnswerType = (string?)OracleUdt.GetValue(con, udt, "ANSWER_TYPE");
            DetailedAnswerText = (string?)OracleUdt.GetValue(con, udt, "DETAILED_ANSWER_TEXT");
            PotentialAnswerID = (Int64?)OracleUdt.GetValue(con, udt, "POTENTIAL_ANSWER_ID");
            CustSelAnswer = (string?)OracleUdt.GetValue(con, udt, "CUST_SEL_ANSWER");
        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoWellCustFormInModel();
        }
    }

    public class DtoMngWellCustFormInModel
    {
        [IDORStrLength]
        public string? CustFormQuesID { get; set; }

        [IDORStrLength]
        public string? CustFormAnsID { get; set; }      

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? AnswerText { get; set; }

        [INPQStringLength(30)]
        [AntiXssText]
        public string? AnswerType { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText]
        public string? DetailedAnswerText { get; set; }

        [IDORStrLength]
        public string? PotentialAnswerID { get; set; }

        [INPQStringLength(30)]
        public string? CustSelAnswer { get; set; }
    }


    public class DtoManageWellnessSurveyOutModel
    {

        [StringLength(4000)]
        public string? AthleteAlertMsg { get; set; }
    }
        #endregion
}
