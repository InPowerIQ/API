using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface IEmergencyContactsBAL
    {
        Tuple<string, IEnumerable<DtoGetEmergencyInfoOutModel>> GetEmergencyInfo(DtoBaseInModel dtoBaseInModel);
        string MngEmergencyInfo(DtoMngEmergencyInfoInModel dtoMngEmergencyInfoInModel);
    }
}
