/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Ruba P                      	        13-Feb-2025               		   Initial
         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_KONGiQ.Models
{

    public class DtoGetCustFormsInModel : DtoBaseInModel
    {
        [INPQStringLength (10)]
        public string? Type { get; set; }

    }
    public class DtoGetFormsOutModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }
        [StringLength(256)]
        public string? CampaignDescription { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? StartDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? EndDate { get; set; }
        [IDORStrLength]
        public string? CustomFormID { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? SubmittedDate { get; set; }
        [StringLength(60)]
        public string? FormDesc { get; set; }
    }
    public class DtoGetCustomFormInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }
        [IDORStrLength]
        public string? CustomFormID { get; set; }
    }
    public class DtoGetCustomFormsOutModel
    {
        public List<DtoSectionOutModel> dtoSectionOutModel { get; set; }
        public List<DtoGetPotentialAnswersOutModel> dtoGetPotentialAnswersOutModel { get; set; }
    }
    public class DtoSectionOutModel
    {
        [StringLength(4000)]
        public string? MainControlID { get; set; }
        [StringLength(4000)]
        public string? DetailAnsControlID { get; set; }
        [Range(0, int.MaxValue)]
        public long? QuesSequenceNumber { get; set; }
        [StringLength(20)]
        public string? AnswerType { get; set; }
        [StringLength(1)]
        public string? GatherDetailAnsFlag { get; set; }
        [StringLength(int.MaxValue)]
        public string? CustFormQuesID { get; set; }
        [StringLength(4000)]
        public string? QuestionText { get; set; }
        [StringLength(10)]
        public string? QuestionNumber { get; set; }
        [Range(0, int.MaxValue)]
        public long? Decimals { get; set; }
        [StringLength(1)]
        public string? PanelReqFlag { get; set; }
        [Range(0, int.MaxValue)]
        public long? CustFormSecID { get; set; }
        [StringLength(4000)]
        public string? SectionText { get; set; }
        [Range(0, float.MaxValue)]
        public decimal? QuesLength { get; set; }
        [Range(0, int.MaxValue)]
        public long? CustFormPanelID { get; set; }
        [StringLength(1)]
        public string? RequiredFlag { get; set; }
        [StringLength(1)]
        public string? GatherDetailAnsReqFlag { get; set; }
        [StringLength(1)]
        public string? LeaveLineBeforeFlag { get; set; }
        [StringLength(4000)]
        public string? PanelHintText { get; set; }
        [StringLength(4000)]
        public string? SectionHintText { get; set; }
        [StringLength(4000)]
        public string? HelpText { get; set; }
        [StringLength(4000)]
        public string? HintText { get; set; }
        [StringLength(60)]
        public string? PanelDesc { get; set; }
        [Range(0, float.MaxValue)]
        public decimal? SectionCount { get; set; }
        [StringLength(int.MaxValue)]
        public string? CusAnsID { get; set; }
        [StringLength(int.MaxValue)]
        public string? CusAnsText { get; set; }
        [StringLength(4000)]
        public string? CusDetailAnsText { get; set; }
        [StringLength(4000)]
        public string? AnsSelections { get; set; }
        [StringLength(120)]
        public string? DatevalidationRangeFrom { get; set; }
        [StringLength(120)]
        public string? DatevalidationRangeTo { get; set; }
    }
    public class DtoGetPotentialAnswersOutModel
    {
        [Range(0, int.MaxValue)]
        public long cust_pot_ans_id { get; set; }
        [StringLength(255)]
        public string? PotentialAnswer { get; set; }
        [StringLength(int.MaxValue)]
        public string? cust_form_ques_id { get; set; }
        [StringLength(1)]
        public string? gather_detail_ans_req_flag { get; set; }
        [Range(0, int.MaxValue)]
        public long display_seq { get; set; }
        [Range(0, float.MaxValue)]
        public decimal Maxlength { get; set; }
    }
    public class DtoSaveAutoCFInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }
        [INPQStringLength(int.MaxValue)]
        public string? AnswerText { get; set; }
        [INPQStringLength(4000)]
        [AntiXssText]
        public string? DetailAnswerText { get; set; }
        [INPQStringLength(4000)]
        [AntiXssText]
        public string? PotAns { get; set; }
        [IDORStrLength]
        public string? QuesID { get; set; }
        [IDORStrLength]
        public string? AnsID { get; set; }
    }
    public class DtoCustomFormSubmitInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }

    }
    public class DtoGetCFErrorListInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? CampaignID { get; set; }
    }
    public class DtoGetCFErrorListOutModel
    {
        [StringLength(255)]
        public string? Panel { get; set; }
        [Range(0, 3)]
        public long? DisplaySeq { get; set; }
        [StringLength(255)]
        public string? Section { get; set; }
        [StringLength(4000)]
        public string? QuestionText { get; set; }
        [StringLength(120)]
        public string? ValidationRangeFrom { get; set; }
        [StringLength(120)]
        public string? ValidationRangeTo { get; set; }
        [StringLength(500)]
        public string? ValidationResult { get; set; }
        [IDORStrLength]
        public string? CustFormQuesID { get; set; }
        [StringLength(10)]
        public string? QuestionNumber { get; set; }
    }   
}
