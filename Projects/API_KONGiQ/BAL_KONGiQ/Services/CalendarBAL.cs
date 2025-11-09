/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 26-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class CalendarBAL : ICalendarBAL
    {
        private CalendarDAL _calendarDAL;

        public CalendarBAL()
        {
            _calendarDAL = new CalendarDAL();
        }

        #region GetCalendar Start

        public Tuple<string, IEnumerable<DtoGetCalendarOutModel>> GetCalendar(DtoGetCalendarInModel dtoGetCalendarInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode)
        {
            try
            {
                return _calendarDAL.GetCalendar(dtoGetCalendarInModel, strengthColorCode, performanceColorCode, nutritionColorCode, academicColorCode);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetCalendarScheduleAppointments Start

        public Tuple<string, IEnumerable<DtoGetCalendarScheduleAppointmentsOutModel>> GetCalendarScheduleAppointments(DtoGetCalendarScheduleAppointmentsInModel dtoGetCalendarScheduleAppointmentsInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode)
        {
            try
            {
                return _calendarDAL.GetCalendarScheduleAppointments(dtoGetCalendarScheduleAppointmentsInModel, strengthColorCode, performanceColorCode, nutritionColorCode, academicColorCode);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarScheduleAppointmentsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetEventParticipants Start

        public Tuple<string, IEnumerable<DtoGetEventParticipantsOutModel>> GetEventParticipants(DtoGetEventParticipantsInModel dtoGetEventParticipantsInModel)
        {
            try
            {
                return _calendarDAL.GetEventParticipants(dtoGetEventParticipantsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEventParticipantsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetParentCalendar Start

        public Tuple<string, IEnumerable<DtoGetParentCalendarOutModel>> GetParentCalendar(DtoGetParentCalendarInModel dtoGetParentCalendarInModel)
        {
            try
            {
                return _calendarDAL.GetParentCalendar(dtoGetParentCalendarInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetParentCalendarAppointments Start

        public Tuple<string, IEnumerable<DtoGetParentCalendarAppointmentsOutModel>> GetParentCalendarAppointments(DtoGetParentCalendarAppointmentsInModel dtoGetParentCalendarAppointmentsInModel)
        {
            try
            {
                return _calendarDAL.GetParentCalendarAppointments(dtoGetParentCalendarAppointmentsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarAppointmentsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetTeamEventDetails Start
        public Tuple<string, DtoGetTeamEventDetailsOutModel> GetTeamEventDetails(DtoGetTeamEventDetailsInModel dtoGetTeamEventDetailsInModel)
        {
            try
            {
                return _calendarDAL.GetTeamEventDetails(dtoGetTeamEventDetailsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventDetailsInModel.Token);
                return null; ;
            }
        }
        #endregion
    }
}
