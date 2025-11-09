/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 26-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface ICalendarBAL
    {
        #region GetCalendar Start

        Tuple<string, IEnumerable<DtoGetCalendarOutModel>> GetCalendar(DtoGetCalendarInModel dtoGetCalendarInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode);

        #endregion

        #region GetCalendarScheduleAppointments Start

        Tuple<string, IEnumerable<DtoGetCalendarScheduleAppointmentsOutModel>> GetCalendarScheduleAppointments(DtoGetCalendarScheduleAppointmentsInModel dtoGetCalendarScheduleAppointmentsInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode);

        #endregion

        #region GetEventParticipants Start

        Tuple<string, IEnumerable<DtoGetEventParticipantsOutModel>> GetEventParticipants(DtoGetEventParticipantsInModel dtoGetEventParticipantsInModel);

        #endregion

        #region GetParentCalendar Start

        Tuple<string, IEnumerable<DtoGetParentCalendarOutModel>> GetParentCalendar(DtoGetParentCalendarInModel dtoGetParentCalendarInModel);

        #endregion

        #region GetParentCalendarAppointments Start

        Tuple<string, IEnumerable<DtoGetParentCalendarAppointmentsOutModel>> GetParentCalendarAppointments(DtoGetParentCalendarAppointmentsInModel dtoGetParentCalendarAppointmentsInModel);

        #endregion

        #region GetTeamEventDetails Start

        Tuple<string, DtoGetTeamEventDetailsOutModel> GetTeamEventDetails(DtoGetTeamEventDetailsInModel dtoGetTeamEventDetailsInModel);

        #endregion

    }
}
