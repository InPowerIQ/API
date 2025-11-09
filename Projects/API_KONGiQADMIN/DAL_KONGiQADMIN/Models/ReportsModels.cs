/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_KONGiQADMIN.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoBOTelerikReportTrmtInModel : DtoBaseInModel
    {
        [INPQStringLength(75)]
        [INPQRequired]
        [AntiXssText]
        public string reportName { get; set; }

        public List<DtoRunReportValDtlsInModel> dtoRunReportValDtlsInModel { get; set; }

        [INPQStringLength(15)]
        [INPQRequired]
        [AntiXssText]
        public string destFileFormat { get; set; }
    }

    public class DtoRunBOReportInModel : DtoBaseInModel
    {
        [INPQStringLength(75)]
        [INPQRequired]
        [AntiXssText]
        public string? ReportName { get; set; }

        [INPQRequired]
        public List<string[]>? ParamList { get; set; }

        [INPQStringLength(15)]
        [INPQRequired]
        [AntiXssText]
        public string? DestFileFormat { get; set; }
    }

    public class DtoRunBOReportOutModel
    {
        [StringLength(4000)]
        public string? ErrMsg { get; set; }

        [StringLength(75)]
        public string? FileName { get; set; }

        [INPQRequired]
        public byte[]? OutFile { get; set; }
    }

    public class DtoRunReportValInModel : DtoBaseInModel
    {
        public List<DtoRunReportValDtlsInModel> dtoRunReportValDtlsInModel { get; set; }
    }

    public class DtoRunReportValDtlsInModel
    {
        [StringLength(60)]
        public string? ParameterName { get; set; }

        [StringLength(60)]
        public string? ParameterValue { get; set; }
    }

    [OracleCustomTypeMapping("ecs.run_rep_value_TAB_TYPE")]
    public class DtoReportValDetailsInModelsLst : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoReportValDetailsInModels[] objSendInvite;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objSendInvite);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objSendInvite = (DtoReportValDetailsInModels[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoReportValDetailsInModelsLst();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoReportValDetailsInModels[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoReportValDetailsInModelsLst Null
        {
            get
            {
                DtoReportValDetailsInModelsLst obj = new DtoReportValDetailsInModelsLst();
                obj.ObjectIsNull = true;
                return obj;
            }
        }
    }

    [OracleCustomTypeMapping("ecs.run_rep_value_rec_type")]
    public class DtoReportValDetailsInModels : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;

        [OracleObjectMapping("PARAMETER_NAME")]
        public string? ParamName { get; set; }
        [OracleObjectMapping("PARAMETER_VALUE")]
        public string? ParamValue { get; set; }

        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, "PARAMETER_NAME", ParamName);
            OracleUdt.SetValue(con, udt, "PARAMETER_VALUE", ParamValue);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            ParamName = (string)OracleUdt.GetValue(con, udt, "PARAMETER_NAME");
            ParamValue = (string)OracleUdt.GetValue(con, udt, "PARAMETER_VALUE");
        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoReportValDetailsInModels();
        }
    }
}
