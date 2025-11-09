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
    public class InsuranceCardsBAL : IInsuranceCardsBAL
    {
        private InsuranceCardsDAL _insuranceCardsDAL;

        public InsuranceCardsBAL()
        {
            _insuranceCardsDAL = new InsuranceCardsDAL();
        }
        public Tuple<string, DtoGetInsuranceDetailsOutModel> GetStuInsCardDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _insuranceCardsDAL.GetStuInsCardDetails(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetNexttDocScanImageOutModel> GetNexttDocCardImage(DtoGetNexttDocScanImageInModel dtoGetNexttDocScanImageInModel)
        {
            try
            {
                return _insuranceCardsDAL.GetNexttDocCardImage(dtoGetNexttDocScanImageInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNexttDocScanImageInModel.Token);
                return null; 
            }
        }
        public string MngNexttDocScanImage(DtoMngNexttDocScanImageInModel dtoMngNexttDocScanImageInModel, string ipAddress, string UserAgent)
        {
            try
            {
                return _insuranceCardsDAL.MngNexttDocScanImage(dtoMngNexttDocScanImageInModel, ipAddress, UserAgent);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngNexttDocScanImageInModel.Token);
                return null; 
            }
        }
    }
}
