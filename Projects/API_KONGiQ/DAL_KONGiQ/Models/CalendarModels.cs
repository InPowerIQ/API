/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 26-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{

    #region GetCalendar
    public class DtoGetCalendarInModel : DtoBaseInModel
    {

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Month { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Year { get; set; }

    }

    public class DtoGetCalendarOutModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [StringLength(20)]       
        public string? Source { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

        [StringLength(4000)]
        public string? ColorCode { get; set; }

    }
    #endregion

    #region GetCalendarScheduleAppointments
    public class DtoGetCalendarScheduleAppointmentsInModel : DtoBaseInModel
    {

        [DataType(DataType.Date)]
        public DateTime? ScheduleDate { get; set; }

    }

    public class DtoGetCalendarScheduleAppointmentsOutModel
    {
        [IDORStrLength]
        public string? SchHdrID { get; set; }

        [StringLength(20)]
        public string? Source { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        [StringLength(4000)]
        public string? Venue { get; set; }

        [StringLength(4000)]
        public string? ToolTip { get; set; }

        [StringLength(10)]
        public string? ColorCode { get; set; }

        [StringLength(255)]
        public string? Subject { get; set; }

        [StringLength(120)]
        public string? ScheduleName { get; set; }

    }
    #endregion

    #region GetEventParticipants
    public class DtoGetEventParticipantsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? TeamEventApptId { get; set; }
    }

    public class DtoGetEventParticipantsOutModel
    {
        [StringLength(200)]
        public string? Name { get; set; }
    }
    #endregion

    #region GetParentCalendar
    public class DtoGetParentCalendarInModel : DtoBaseInModel
    {

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Month { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Year { get; set; }

    }

    public class DtoGetParentCalendarOutModel
    {

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

        [StringLength(1)]
        public string? TestStrength { get; set; }

    }
    #endregion

    #region GetParentCalendarAppointments
    public class DtoGetParentCalendarAppointmentsInModel : DtoBaseInModel
    {

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

    }

    public class DtoGetParentCalendarAppointmentsOutModel
    {
        [IDORStrLength]
        public string? ActivityID { get; set; }

        [StringLength(255)]
        public string? ActivityName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

        [StringLength(1)]
        public string? TestStrength { get; set; }
    }
    #endregion

    #region GetTeamEventDetails start
    public class DtoGetTeamEventDetailsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? TeamEventApptID { get; set; }
    }
    public class DtoGetTeamEventDetailsOutModel
    {
        [StringLength(10)]
        public string? Context { get; set; }

        [StringLength(10)]
        public string? EventType { get; set; }

        [StringLength(60)]
        public string? EventGroup { get; set; }

        [StringLength(225)]
        public string? Notes { get; set; }

        [StringLength(1)]
        public string? Attendance { get; set; }

        [StringLength(4000)]
        public string? ParticipantNotes { get; set; }

        [StringLength(4000)]
        public string? EventNotes { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EventFromDateTime { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EventToDateTime { get; set; }

        [StringLength(60)]
        public string? Venue { get; set; }

        [StringLength(60)]
        public string? Activity { get; set; }

        [StringLength(97)]
        public string? Organizers { get; set; }

        [StringLength(10)]
        public string? PartCount { get; set; }

        [StringLength(86)]
        public string? SeatNo { get; set; }
    }

    #endregion

}
