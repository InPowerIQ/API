/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                           18-Feb-2025                       Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    public class PIIBrowKeyInModel : DtoBaseInModel
    {
        [StringLength(300)]
        public string? BrowPubKey { get; set; }
    }
    public class PIIAPIKeyOutModel
    {
        [StringLength(300)]
        public string? ApiPubKey { get; set; }
    }
}
