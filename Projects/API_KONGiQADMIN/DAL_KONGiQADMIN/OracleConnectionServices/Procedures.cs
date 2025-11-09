using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.OracleConnectionServices
{
    public static class Procedures
    {
        #region Login
        public static readonly string MOBILE_VAL_LOGIN = "INPQ_ADM_MOBILE_LOGIN_PKG.MOBILE_VAL_LOGIN";
        public static readonly string GET_APP_DATA = "API_KONG_ADM_PKG.GET_APP_DATA";
        #endregion

        #region Login Credential        
        public static readonly string REQUEST_FORGOT_CREDENTIAL = "INPQ_ADM_MOBILE_LOGIN_PKG.REQUEST_FORGOT_CREDENTIAL";
        public static readonly string FORGOT_USERID_PASSWORD = "INPQ_ADM_MOBILE_LOGIN_PKG.FORGOT_USERID_PASSWORD";
        public static readonly string MOBILE_VAL_TFA_CODE = "INPQ_ADM_MOBILE_LOGIN_PKG.MOBILE_VAL_TFA_CODE";
        public static readonly string MBL_CHANGE_PWD = "INPQ_ADM_MOBILE_LOGIN_PKG.MBL_CHANGE_PWD";
        #endregion

        #region CommonMobileApp
        public static readonly string GET_KONGIQ_ADMIN_WID_LIST = "MOBILE_WIDGET_PKG.GET_KONGIQ_ADMIN_WID_LIST";
        public static readonly string CHANGE_PWD = "API_KONG_ADM_PKG.CHANGE_PWD";
        public static readonly string MNG_ADS_STU_ALLERGY = "API_KONG_ADM_PKG.MNG_ADS_STU_ALLERGY";
        public static readonly string GET_BILLABLE_FLAG_CNT = "API_KONG_ADM_PKG.GET_BILLABLE_FLAG_CNT";
        public static readonly string GET_PARTY_DETAILS = "API_KONG_ADM_PKG.GET_PARTY_DETAILS";
        public static readonly string GET_USER_NAME = "API_KONG_ADM_PKG.GET_USER_NAME";
        public static readonly string GET_TEAM_EVENT_APPTS = "API_KONG_ADM_PKG.GET_TEAM_EVENT_APPTS";
        public static readonly string MNG_COVID_TEST_RESULT = "API_KONG_ADM_PKG.MNG_COVID_TEST_RESULT";
        public static readonly string GET_ATTACHMENT_TYPES = "API_KONG_ADM_PKG.GET_ATTACHMENT_TYPES";
        public static readonly string GET_COVID19_GROUPS = "API_KONG_ADM_PKG.GET_COVID19_GROUPS";
        public static readonly string GET_ADM_UNREAD_IN_APP_MSG_CNT = "API_KONG_ADM_PKG.GET_ADM_UNREAD_IN_APP_MSG_CNT";
        public static readonly string GET_ADM_UNREAD_MSG_CNT = "API_KONG_ADM_PKG.GET_ADM_UNREAD_MSG_CNT";
        public static readonly string GET_ADM_UNREAD_SURVEY_CNT = "API_KONG_ADM_PKG.GET_ADM_UNREAD_SURVEY_CNT";
        public static readonly string GET_ADM_UNREAD_SURVEY_ALERT = "API_KONG_ADM_PKG.GET_ADM_UNREAD_SURVEY_ALERT";
        public static readonly string GET_ADM_UNREAD_IN_APP_MSG = "API_KONG_ADM_PKG.GET_ADM_UNREAD_IN_APP_MSG";
        public static readonly string GET_MY_EVENTS = "API_KONG_ADM_PKG.GET_MY_EVENTS";
        public static readonly string GET_MY_PROFILE = "API_KONG_ADM_PKG.GET_MY_PROFILE";
        public static readonly string CHANGE_USERNAME_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.CHANGE_USERNAME_APP";
        public static readonly string CHK_AVAILABLE_USERID = "INPQ_ADM_MOBILE_LOGIN_PKG.CHK_AVAILABLE_USERID";
        public static readonly string GET_MY_TRUSTED_DEVICES = "INPQ_ADM_MOBILE_LOGIN_PKG.GET_MY_TRUSTED_DEVICES";
        public static readonly string DEL_TRUSTED_DEVICES = "INPQ_ADM_MOBILE_LOGIN_PKG.DEL_TRUSTED_DEVICES";
        public static readonly string MNG_MY_CONTACT_INFO = "INPQ_ADM_MOBILE_LOGIN_PKG.MNG_MY_CONTACT_INFO";
        public static readonly string VAL_MY_TFA_CODE = "INPQ_ADM_MOBILE_LOGIN_PKG.VAL_MY_TFA_CODE";
        public static readonly string MNG_COVID_TEST_RESULT_IMG = "API_KONG_ADM_PKG.MNG_COVID_TEST_RESULT_IMG";
        #endregion

        #region TFA
        public static readonly string GET_TFA_INFO_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.GET_TFA_INFO_APP";
        public static readonly string SEND_TFA_CODE_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.SEND_TFA_CODE_APP";
        public static readonly string VAL_TFA_CODE_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.VAL_TFA_CODE_APP";
        public static readonly string VAL_COOKIE_CORE_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.VAL_COOKIE_CORE_APP";
        #endregion

        #region Logout
        public static readonly string VALIDATE_LOGOUT_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.VALIDATE_LOGOUT_APP";
        #endregion

        #region Application Log and Activity Log
        public static readonly string MNG_ACT_LOG_APP = "API_KONG_ADM_PKG.MNG_ACT_LOG_APP";
        public static readonly string SET_LOG_APP_VALS = "API_KONG_ADM_PKG.SET_LOG_APP_VALS";
        #endregion

        #region Manage Token Details
        public static readonly string MNG_TOKEN_DTL_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.MNG_TOKEN_DTL_APP";
        #endregion

        #region Token Verification
        public static readonly string VAL_TOKEN_STATUS_APP = "INPQ_ADM_MOBILE_LOGIN_PKG.VAL_TOKEN_STATUS_APP";
        public static readonly string VAL_REFRESH_TOKEN = "INPQ_ADM_MOBILE_LOGIN_PKG.VAL_REFRESH_TOKEN";
        #endregion

        #region Can User Access Menu
        public static readonly string EE_CAN_ACC_APP_MENU = "API_KONG_ADM_PKG.EE_CAN_ACC_APP_MENU";
        #endregion

        #region For PII
        public static readonly string SET_PII_KEY_MOB_VALS = "API_KONG_ADM_PKG.SET_PII_KEY_MOB_VALS";
        #endregion

        #region REPORT
        public static readonly string CREATE_REPORT_VALUES = "API_REP_PKG.CREATE_REPORT_VALUES";
        public static readonly string GET_MANU_VOID_CHECK = "API_REP_PKG.GET_MANU_VOID_CHECK";
        public static readonly string REP_EXPORT_ATTACH = "API_REPORTS_PKG.REP_EXPORT_ATTACH";
        public static readonly string GET_BLOB_PATH = "API_REPORTS_PKG.GET_BLOB_PATH";
        public static readonly string CREATE_TRMT_BATID = "API_REPORTS_PKG.CREATE_TRMT_BATID";
        public static readonly string GET_PORTAL_ATTACH = "API_REPORTS_PKG.GET_PORTAL_ATTACH";
        #endregion

        #region Notifications
        public static readonly string GET_MESSAGE_TRANSACTIONS = "API_KONG_ADM_NOTIFY_PKG.GET_MESSAGE_TRANSACTIONS";
        public static readonly string UPD_APP_NOTIFICATION = "API_KONG_ADM_NOTIFY_PKG.UPD_APP_NOTIFICATION";
        public static readonly string SEND_REPLY_MESSAGE = "API_KONG_ADM_NOTIFY_PKG.SEND_REPLY_MESSAGE";
        public static readonly string DELETE_TXN = "API_KONG_ADM_NOTIFY_PKG.DELETE_TXN";
        public static readonly string GET_MSG_TXN_DTL = "API_KONG_ADM_NOTIFY_PKG.GET_MSG_TXN_DTL";
        public static readonly string UPD_ACK_NOTIFICATIONS = "API_KONG_ADM_NOTIFY_PKG.UPD_ACK_NOTIFICATIONS";
        public static readonly string GET_SEND_MESSAGES = "API_KONG_ADM_NOTIFY_PKG.GET_SEND_MESSAGES";
        public static readonly string GET_VIEW_MESSAGES = "API_KONG_ADM_NOTIFY_PKG.GET_VIEW_MESSAGES";
        public static readonly string GET_RECIPIENT_LIST = "API_KONG_ADM_NOTIFY_PKG.GET_RECIPIENT_LIST";
        public static readonly string GET_ADMIN_APP_NOTIFICATION = "API_KONG_ADM_NOTIFY_PKG.GET_ADMIN_APP_NOTIFICATION";
        #endregion

        #region  ADS ATTACHMENTS
        public static readonly string UPLOAD_BYTE_ATTACHMENT = "API_KONG_ADM_ATT_PKG.UPLOAD_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_BYTE_ATTACHMENT = "API_KONG_ADM_ATT_PKG.DOWNLOAD_BYTE_ATTACHMENT";
        public static readonly string UPDATE_ATT_DESC = "API_KONG_ADM_ATT_PKG.UPDATE_ATT_DESC";
        public static readonly string UPDATE_GRP_ATT_INFO = "API_KONG_ADM_ATT_PKG.UPDATE_GRP_ATT_INFO";
        public static readonly string DELETE_ATTACHMENT = "API_KONG_ADM_ATT_PKG.DELETE_ATTACHMENT";
        public static readonly string UPLOAD_PORT_BYTE_ATTACHMENT = "API_KONG_ADM_ATT_PKG.UPLOAD_PORT_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_PORT_BYTE_ATTACHMENT = "API_KONG_ADM_ATT_PKG.DOWNLOAD_PORT_BYTE_ATTACHMENT";
        public static readonly string MNG_PROFILE_ATTACHMENTS = "API_KONG_ADM_ATT_PKG.MNG_PROFILE_ATTACHMENTS";
        public static readonly string GET_ATT_TYPE_ID = "API_REPORTS_PKG.GET_ATT_TYPE_ID";
        #endregion

        #region WellnessSurvey
        public static readonly string GET_SURVEY_RESPONSE = "API_KONG_ADM_WELL_SUR_PKG.GET_SURVEY_RESPONSE";
        public static readonly string GET_ACTIVE_CAMP = "API_KONG_ADM_WELL_SUR_PKG.GET_ACTIVE_CAMP";
        public static readonly string GET_SURVEY_STATUS = "API_KONG_ADM_WELL_SUR_PKG.GET_SURVEY_STATUS";
        public static readonly string GET_SURVEY_RESPONSE_DTLS = "API_KONG_ADM_WELL_SUR_PKG.GET_SURVEY_RESPONSE_DTLS";
        #endregion

        #region  Set Group and Get Groups and Group Logo
        public static readonly string GET_APP_GROUPS = "BO_APP_LOGIN_PKG.GET_APP_GROUPS";
        public static readonly string GET_APP_GROUP_LOGO = "BO_APP_LOGIN_PKG.GET_APP_GROUP_LOGO";
        public static readonly string SET_APP_GROUP = "BO_APP_LOGIN_PKG.SET_APP_GROUP";

        public static readonly string GET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.GET_SESSION_VAL_APP";
        public static readonly string SET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.SET_SESSION_VAL_APP";

        public static readonly string GET_STU_SPORTS = "API_KONG_ADM_PKG.GET_STU_SPORTS";
        public static readonly string GET_STU_CLASS = "API_KONG_ADM_PKG.GET_STU_CLASS";
        #endregion

        #region SearchStudents
        public static readonly string GET_MY_ATHLETES = "API_KONG_ADM_SEARCH_STU_PKG.GET_MY_ATHLETES";
        #endregion

        #region Treatment
        public static readonly string GET_INJURY_INCIDENTS = "API_KONG_ADM_TRMT_PKG.GET_INJURY_INCIDENTS";
        public static readonly string GET_TREATMENTS = "API_KONG_ADM_TRMT_PKG.GET_TREATMENTS";
        public static readonly string GET_ATHLETIC_TRAINERS = "API_KONG_ADM_TRMT_PKG.GET_ATHLETIC_TRAINERS";
        public static readonly string MNG_TRMT_HDRS = "API_KONG_ADM_TRMT_PKG.MNG_TRMT_HDRS";
        public static readonly string MNG_TRMT_DTLS = "API_KONG_ADM_TRMT_PKG.MNG_TRMT_DTLS";
        public static readonly string GET_PREV_TREATMENT_CHECKIN = "API_KONG_ADM_TRMT_PKG.GET_PREV_TREATMENT_CHECKIN";
        public static readonly string MNG_STU_TRMT_CHECK_IN = "API_KONG_ADM_TRMT_PKG.MNG_STU_TRMT_CHECK_IN";
        public static readonly string GET_DEC_TRMT_ID = "API_KONG_ADM_TRMT_PKG.GET_DEC_TRMT_ID";
        #endregion Treatment

        #region AthleteInformation
        public static readonly string GET_STU_SPORT_POS = "API_KONG_ADM_STU_DET_PKG.GET_STU_SPORT_POS";
        public static readonly string GET_ATHLETE_INFO = "API_KONG_ADM_STU_DET_PKG.GET_ATHLETE_INFO";
        public static readonly string GET_UOM = "API_KONG_ADM_STU_DET_PKG.GET_UOM";
        public static readonly string GET_FILE_ATTACHMENTS = "API_KONG_ADM_STU_DET_PKG.GET_FILE_ATTACHMENTS";
        public static readonly string GET_MEDICAL_ALERTS = "API_KONG_ADM_STU_DET_PKG.GET_MEDICAL_ALERTS";
        public static readonly string UNLOCK_USER = "API_KONG_ADM_STU_DET_PKG.UNLOCK_USER";
        public static readonly string GET_STR_TRAININGS = "API_KONG_ADM_STU_DET_PKG.GET_STR_TRAININGS";
        public static readonly string GET_WGT_HIST_GRAPH = "API_KONG_ADM_STU_DET_PKG.GET_WGT_HIST_GRAPH";
        public static readonly string GET_STR_HIST_GRAPH = "API_KONG_ADM_STU_DET_PKG.GET_STR_HIST_GRAPH";
        public static readonly string MNG_COVID_SURVEY_CLR_FLAG = "API_KONG_ADM_STU_DET_PKG.MNG_COVID_SURVEY_CLR_FLAG";
        public static readonly string MNG_ATHLETE_INFO = "API_KONG_ADM_STU_DET_PKG.MNG_ATHLETE_INFO";
        public static readonly string MNG_CONTACT_INFO = "API_KONG_ADM_STU_DET_PKG.MNG_CONTACT_INFO";
        public static readonly string GET_ALLERGY_TYPE = "API_KONG_ADM_STU_DET_PKG.GET_ALLERGY_TYPE";
        public static readonly string GET_EDIT_ALERTS = "API_KONG_ADM_STU_DET_PKG.GET_EDIT_ALERTS";
        public static readonly string REQ_ADS_NEW_USER_INVITES = "API_KONG_ADM_STU_DET_PKG.REQ_ADS_NEW_USER_INVITES";
        public static readonly string GET_STUDENT_SPORTS = "API_KONG_ADM_STU_DET_PKG.GET_STUDENT_SPORTS";
        #endregion AthleteInformation

        #region SendSchedule
        public static readonly string GET_TIME_ZONE = "API_KONG_ADM_SEND_SCH_PKG.GET_TIME_ZONE";
        public static readonly string GET_ALERT_TIME_ZONE = "API_KONG_ADM_SEND_SCH_PKG.GET_ALERT_TIME_ZONE";
        public static readonly string GET_ADMIN_CONTEXT_INFORMATION = "API_KONG_ADM_SEND_SCH_PKG.GET_ADMIN_CONTEXT_INFORMATION";
        public static readonly string GET_STUDENT_RECIPIENTS = "API_KONG_ADM_SEND_SCH_PKG.GET_STUDENT_RECIPIENTS";
        public static readonly string GET_SELECT_RECIPIENTS = "API_KONG_ADM_SEND_SCH_PKG.GET_SELECT_RECIPIENTS";
        public static readonly string GET_EDIT_RECIPIENTS = "API_KONG_ADM_SEND_SCH_PKG.GET_EDIT_RECIPIENTS";
        public static readonly string GET_PERSONAL_RECIPIENTS = "API_KONG_ADM_SEND_SCH_PKG.GET_PERSONAL_RECIPIENTS";
        public static readonly string MNG_MESSAGE_TXNS = "API_KONG_ADM_SEND_SCH_PKG.MNG_MESSAGE_TXNS";
        public static readonly string GET_ADM_STAFF_RECIPIENTS = "API_KONG_ADM_SEND_SCH_PKG.GET_ADM_STAFF_RECIPIENTS";
        public static readonly string GET_STUDENT_INFO = "API_KONG_ADM_SEND_SCH_PKG.GET_STUDENT_INFO";
        #endregion
    }
}

