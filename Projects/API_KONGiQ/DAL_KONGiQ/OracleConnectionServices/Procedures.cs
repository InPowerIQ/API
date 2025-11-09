/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S	                            11-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.OracleConnectionServices
{
    public static class Procedures
    {
        //Login
        public static readonly string MOBILE_VAL_LOGIN = "INPQ_MOBILE_LOGIN_PKG.MOBILE_VAL_LOGIN";
        public static readonly string GET_APP_DATA = "API_KONGIQ_PKG.GET_APP_DATA";

        //Login Credential        
        public static readonly string REQUEST_FORGOT_CREDENTIAL = "INPQ_MOBILE_LOGIN_PKG.REQUEST_FORGOT_CREDENTIAL";
        public static readonly string FORGOT_USERID_PASSWORD = "INPQ_MOBILE_LOGIN_PKG.FORGOT_USERID_PASSWORD";
        public static readonly string MOBILE_VAL_TFA_CODE = "INPQ_MOBILE_LOGIN_PKG.MOBILE_VAL_TFA_CODE";
        public static readonly string MBL_CHANGE_PWD = "INPQ_MOBILE_LOGIN_PKG.MBL_CHANGE_PWD";


        //TFA
        public static readonly string GET_TFA_INFO_APP = "INPQ_MOBILE_LOGIN_PKG.GET_TFA_INFO_APP";
        public static readonly string SEND_TFA_CODE_APP = "INPQ_MOBILE_LOGIN_PKG.SEND_TFA_CODE_APP";
        public static readonly string VAL_TFA_CODE_APP = "INPQ_MOBILE_LOGIN_PKG.VAL_TFA_CODE_APP";
        public static readonly string VAL_COOKIE_CORE_APP = "INPQ_MOBILE_LOGIN_PKG.VAL_COOKIE_CORE_APP";

        //Logout
        public static readonly string VALIDATE_LOGOUT_APP = "INPQ_MOBILE_LOGIN_PKG.VALIDATE_LOGOUT_APP";

        //Application Log and Activity Log
        public static readonly string MNG_ACT_LOG_APP = "API_KONGIQ_PKG.MNG_ACT_LOG_APP";
        public static readonly string SET_LOG_APP_VALS = "API_KONGIQ_PKG.SET_LOG_APP_VALS";

        //Manage Token Details
        public static readonly string MNG_TOKEN_DTL_APP = "INPQ_MOBILE_LOGIN_PKG.MNG_TOKEN_DTL_APP";

        //Token Verification
        public static readonly string VAL_TOKEN_STATUS_APP = "INPQ_MOBILE_LOGIN_PKG.VAL_TOKEN_STATUS_APP";
        public static readonly string VAL_REFRESH_TOKEN = "INPQ_MOBILE_LOGIN_PKG.VAL_REFRESH_TOKEN";

        //Can User Access Menu
        public static readonly string EE_CAN_ACC_APP_MENU = "API_KONGIQ_PKG.EE_CAN_ACC_APP_MENU";

        //For PII
        public static readonly string SET_PII_KEY_MOB_VALS = "API_KONGIQ_PKG.SET_PII_KEY_MOB_VALS";

        //CommonMobileApp 
        public static readonly string GET_KONGIQ_WIDGET_LIST = "MOBILE_WIDGET_PKG.GET_KONGIQ_WIDGET_LIST";
        public static readonly string GET_PARENT_GUARDIAN = "API_KONGIQ_PKG.GET_PARENT_GUARDIAN";
        public static readonly string MNG_AUTH_STU_BY_PARENT = "API_KONGIQ_PKG.MNG_AUTH_STU_BY_PARENT";
        public static readonly string GET_MY_PROFILE = "API_KONGIQ_PKG.GET_MY_PROFILE";
        public static readonly string GET_UNREAD_APP_CT = "API_KONGIQ_PKG.GET_UNREAD_APP_CT";
        public static readonly string GET_UNREAD_INAPP_MSG = "API_KONGIQ_PKG.GET_UNREAD_INAPP_MSG";
        public static readonly string GET_FORMS_CNT = "API_KONGIQ_PKG.GET_FORMS_CNT";
        public static readonly string GET_INCOMPLETE_FORM = "API_KONGIQ_PKG.GET_INCOMPLETE_FORM";
        public static readonly string GET_UNREAD_MSG_CNT = "API_KONGIQ_PKG.GET_UNREAD_MSG_CNT";
        public static readonly string GET_MY_ALERT_MSG = "API_KONGIQ_PKG.GET_MY_ALERT_MSG";
        public static readonly string GET_MY_CNCT_USER_NAME = "API_KONGIQ_PKG.GET_MY_CNCT_USER_NAME";
        public static readonly string CHANGE_USERNAME_APP = "INPQ_MOBILE_LOGIN_PKG.CHANGE_USERNAME_APP";
        public static readonly string GET_COVID_19_STATUS = "API_KONGIQ_PKG.GET_COVID_19_STATUS";
        public static readonly string CHANGE_STU_PAR_PWD = "API_KONGIQ_PKG.CHANGE_STU_PAR_PWD";
        public static readonly string GET_PARENT_DETAILS = "API_KONGIQ_PAR_PKG.GET_PARENT_DETAILS";
        public static readonly string GET_STATE = "API_KONGIQ_PKG.GET_STATE";
        public static readonly string MNG_PARENT_GUARDIANS = "API_KONGIQ_PAR_PKG.MNG_PARENT_GUARDIANS";
        public static readonly string CHK_AVAILABLE_USERID = "INPQ_MOBILE_LOGIN_PKG.CHK_AVAILABLE_USERID";

        //Stu ATTACHMENTS
        public static readonly string UPLOAD_MY_BYTE_ATTACHMENT = "API_KONGIQ_ATT_PKG.UPLOAD_MY_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_MY_BYTE_ATTACHMENT = "API_KONGIQ_ATT_PKG.DOWNLOAD_MY_BYTE_ATTACHMENT";
        public static readonly string UPDATE_MY_ATT_DESC = "API_KONGIQ_ATT_PKG.UPDATE_MY_ATT_DESC";
        public static readonly string DELETE_MY_ATTACHMENT = "API_KONGIQ_ATT_PKG.DELETE_MY_ATTACHMENT";
        public static readonly string UPLOAD_MY_PORT_BYTE_ATTACHMENT = "API_KONGIQ_ATT_PKG.UPLOAD_MY_PORT_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_MY_PORT_BYTE_ATTACHMENT = "API_KONGIQ_ATT_PKG.DOWNLOAD_MY_PORT_BYTE_ATTACHMENT";
        public static readonly string GET_ATT_TYPE_ID = "API_REPORTS_PKG.GET_ATT_TYPE_ID";
        public static readonly string GET_PORTAL_ATTACH = "API_REPORTS_PKG.GET_PORTAL_ATTACH";
        public static readonly string MNG_PROFILE_ATTACHMENTS = "API_KONGIQ_ATT_PKG.MNG_PROFILE_ATTACHMENTS";

        //REPORT
        public static readonly string CREATE_REPORT_VALUES = "API_REP_PKG.CREATE_REPORT_VALUES";
        public static readonly string CREATE_TRMT_BATID = "API_REPORTS_PKG.CREATE_TRMT_BATID";

        //CustomForms
        public static readonly string GET_CUSTOM_FORMS = "API_KONGIQ_CUST_FORM_PKG.GET_CUSTOM_FORMS";
        public static readonly string GET_CUST_FORM_DET = "API_KONGIQ_CUST_FORM_PKG.GET_CUST_FORM_DET";
        public static readonly string MNG_CUS_FORM_AUTO_SAVE = "API_KONGIQ_CUST_FORM_PKG.MNG_CUS_FORM_AUTO_SAVE";
        public static readonly string MNG_CUST_FORM_SUBMIT = "API_KONGIQ_CUST_FORM_PKG.MNG_CUST_FORM_SUBMIT";
        public static readonly string GET_CF_ERROR_LIST = "API_KONGIQ_CUST_FORM_PKG.GET_CF_ERROR_LIST";

        //Notification
        public static readonly string GET_APP_NOTIFICATION = "API_KONGIQ_NOTIFY_PKG.GET_APP_NOTIFICATION";
        public static readonly string UPD_APP_NOTIFICATION = "API_KONGIQ_NOTIFY_PKG.UPD_APP_NOTIFICATION";
        public static readonly string GET_MSG_TRANSACTION = "API_KONGIQ_NOTIFY_PKG.GET_MSG_TRANSACTION";
        public static readonly string GET_MY_MSG_TRANSACTION = "API_KONGIQ_NOTIFY_PKG.GET_MY_MSG_TRANSACTION";
        public static readonly string UPD_ACK_NOTIFICATIONS = "API_KONGIQ_NOTIFY_PKG.UPD_ACK_NOTIFICATIONS";
        public static readonly string GET_MSG_TXN_DTL = "API_KONGIQ_NOTIFY_PKG.GET_MSG_TXN_DTL";
        public static readonly string GET_ACTIVITIES = "API_KONGIQ_NOTIFY_PKG.GET_ACTIVITIES";
        public static readonly string SEND_REPLY_MESSAGE = "API_KONGIQ_NOTIFY_PKG.SEND_REPLY_MESSAGE";

        //Set Group and Get Groups and Group Logo
        public static readonly string GET_APP_GROUPS = "BO_APP_LOGIN_PKG.GET_APP_GROUPS";
        public static readonly string GET_APP_GROUP_LOGO = "BO_APP_LOGIN_PKG.GET_APP_GROUP_LOGO";
        public static readonly string SET_APP_GROUP = "BO_APP_LOGIN_PKG.SET_APP_GROUP";

        //Set and Get Session
        public static readonly string GET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.GET_SESSION_VAL_APP";
        public static readonly string SET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.SET_SESSION_VAL_APP";

        //Strength
        public static readonly string GET_MAXDAY_WORKOUT_DTLS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_MAXDAY_WORKOUT_DTLS";
        public static readonly string GET_PERFORMANCE_TEST_NAME = "API_KONGIQ_STRENGTH_SCH_PKG.GET_PERFORMANCE_TEST_NAME";
        public static readonly string GET_STRENGTH_TRAINING_NAME = "API_KONGIQ_STRENGTH_SCH_PKG.GET_STRENGTH_TRAINING_NAME";
        public static readonly string GET_STR_WORK_OUT_SETS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_STR_WORK_OUT_SETS";
        public static readonly string MNG_SCH_SET_REPS = "API_KONGIQ_STRENGTH_SCH_PKG.MNG_SCH_SET_REPS";
        public static readonly string MNG_SCH_SETS_REPS = "API_KONGIQ_STRENGTH_SCH_PKG.MNG_SCH_SETS_REPS";
        public static readonly string GET_SCH_WORKOUT_DTLS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_SCH_WORKOUT_DTLS";
        public static readonly string GET_SCHEDULE_DTLS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_SCHEDULE_DTLS";
        public static readonly string GET_STR_TRAINING_WORKOUTS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_STR_TRAINING_WORKOUTS";
        public static readonly string GET_STR_GRAPH_DTLS = "API_KONGIQ_STRENGTH_SCH_PKG.GET_STR_GRAPH_DTLS";

        //Calendar
        public static readonly string GET_CALENDAR = "API_KONGIQ_CALENDAR_PKG.GET_CALENDAR";
        public static readonly string GET_CALENDAR_SCH_APPOINTMENT = "API_KONGIQ_CALENDAR_PKG.GET_CALENDAR_SCH_APPOINTMENT";
        public static readonly string GET_EVENT_PARTICIPANTS = "API_KONGIQ_CALENDAR_PKG.GET_EVENT_PARTICIPANTS";
        public static readonly string GET_PARENT_CALENDAR = "API_KONGIQ_CALENDAR_PKG.GET_PARENT_CALENDAR";
        public static readonly string GET_PAR_CAL_APPTS = "API_KONGIQ_CALENDAR_PKG.GET_PAR_CAL_APPTS";
        public static readonly string GET_TEAM_EVENT_DETAILS = "API_KONGIQ_PAR_PKG.GET_TEAM_EVENT_DETAILS";

        //WellnessSurvey
        public static readonly string GET_WELLNESS_FORMS = "API_KONGIQ_WELLNESS_PKG.GET_WELLNESS_FORMS";
        public static readonly string GET_WELLNESS_SER_FORM = "API_KONGIQ_WELLNESS_PKG.GET_WELLNESS_SER_FORM";
        public static readonly string GET_WELL_SER_POTENTIAL_ANS = "API_KONGIQ_WELLNESS_PKG.GET_WELL_SER_POTENTIAL_ANS";
        public static readonly string GET_WELLNESS_ERROR_LIST = "API_KONGIQ_WELLNESS_PKG.GET_WELLNESS_ERROR_LIST";
        public static readonly string MNG_WELL_SURVEY = "API_KONGIQ_WELLNESS_PKG.MNG_WELL_SURVEY";

        //EmergencyContacts
        public static readonly string GET_EMERGENCY_CONTACT = "API_KONGIQ_EMER_CONTACT_PKG.GET_EMERGENCY_CONTACT";
        public static readonly string MNG_EMERGENCY_CONTACTS = "API_KONGIQ_EMER_CONTACT_PKG.MNG_EMERGENCY_CONTACTS";

        //InsuranceCards
        public static readonly string GET_INS_CARD_DETAILS = "API_KONGIQ_INS_CARD_PKG.GET_INS_CARD_DETAILS";
        public static readonly string GET_NEXTT_DOC_IMAGE = "API_KONGIQ_INS_CARD_PKG.GET_NEXTT_DOC_IMAGE";
        public static readonly string MNG_INS_CARD_IMAGE = "API_KONGIQ_INS_CARD_PKG.MNG_INS_CARD_IMAGE";

        //StudentParentInfo
        public static readonly string GET_MY_TRUSTED_DEVICES = "INPQ_MOBILE_LOGIN_PKG.GET_MY_TRUSTED_DEVICES";
        public static readonly string DEL_TRUSTED_DEVICES = "INPQ_MOBILE_LOGIN_PKG.DEL_TRUSTED_DEVICES";
        public static readonly string MNG_MY_CONTACT_INFO = "INPQ_MOBILE_LOGIN_PKG.MNG_MY_CONTACT_INFO";
        public static readonly string VAL_MY_TFA_CODE = "INPQ_MOBILE_LOGIN_PKG.VAL_MY_TFA_CODE";
        public static readonly string SET_APP_STUDENT = "API_KONGIQ_PAR_PKG.SET_APP_STUDENT";
        public static readonly string GET_PARENT_STU_GUARD = "API_KONGIQ_PAR_PKG.GET_PARENT_STU_GUARD";
        public static readonly string SET_GRP_STUDENT = "API_KONGIQ_PAR_PKG.SET_GRP_STUDENT";

        //Performance
        public static readonly string GET_PERFORMANCE_DETAILS = "API_KONGIQ_PERFORMANCE_PKG.GET_PERFORMANCE_DETAILS";
        public static readonly string GET_SCH_PERFORMANCE_DTLS = "API_KONGIQ_PERFORMANCE_PKG.GET_SCH_PERFORMANCE_DTLS";
        public static readonly string GET_PERFORMANCE_ATTEMPTS = "API_KONGIQ_PERFORMANCE_PKG.GET_PERFORMANCE_ATTEMPTS";
        public static readonly string GET_PERFORMANCE_GRAPH_DTLS = "API_KONGIQ_PERFORMANCE_PKG.GET_PERFORMANCE_GRAPH_DTLS";
    }
}

