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
    public class EmergencyContactsBAL : IEmergencyContactsBAL
    {
        private EmergencyContactsDAL _emergencyContactsDAL;
        public EmergencyContactsBAL()
        {
            _emergencyContactsDAL = new EmergencyContactsDAL();
        }
        public Tuple<string, IEnumerable<DtoGetEmergencyInfoOutModel>> GetEmergencyInfo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _emergencyContactsDAL.GetEmergencyInfo(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string MngEmergencyInfo(DtoMngEmergencyInfoInModel dtoMngEmergencyInfoInModel)
        {
            try
            {
                return _emergencyContactsDAL.MngEmergencyInfo(dtoMngEmergencyInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngEmergencyInfoInModel.Token);
                return null;
            }
        }
    }
}
