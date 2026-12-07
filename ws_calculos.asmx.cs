using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace Proyecto_final_Dylan_Artavia
{
    /// <summary>
    /// Summary description for ws_calculos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class ws_calculos : System.Web.Services.WebService
    {
        [WebMethod]
        public decimal CalcularFlete(decimal peso, decimal tarifa)
        {
            return peso * tarifa;
        }
        
        [WebMethod]
        public decimal CalcularImpuestos(decimal valor, decimal porcentaje)
        {
            return valor * porcentaje / 100;
        }

        [WebMethod]
        public decimal CalcularTotal(decimal flete, decimal impuestos)
        {
            return flete + impuestos;
        }
    }
}