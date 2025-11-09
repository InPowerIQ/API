using DAL_KONGiQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQ.Services
{
    public interface IInsuranceCardsBAL 
    {
        Tuple<string, DtoGetInsuranceDetailsOutModel> GetStuInsCardDetails(DtoBaseInModel dtoBaseInModel);
        Tuple<string,DtoGetNexttDocScanImageOutModel> GetNexttDocCardImage(DtoGetNexttDocScanImageInModel dtoGetNexttDocScanImageInModel);
        string MngNexttDocScanImage(DtoMngNexttDocScanImageInModel dtoMngNexttDocScanImageInModel, string ipAddress, string UserAgent);

    }
}
