using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using CuboAPI_FactuSoft.Models;
using CuboAPI_FactuSoft.Servicio;


namespace CuboAPI_FactuSoft.Controllers
{
    //Definiendo la ruta para todos los metodos en este controlador 
    [RoutePrefix("api/reportes")]
    public class ReportesController : ApiController
    {
        //Creando Instancia del servicio
        private readonly CuboService _cuboService = new CuboService();

        //====  Endpoint 1: Ventas por Categoría    =====
        [HttpGet] //Definiendo un metodo get
        [Route("ventas-categoria")]
        public IHttpActionResult GetVentasCategoria()
        {
            //Llamando al servicio
            List<ReporteVentaCategoria> datos = _cuboService.GetVentasPorCategoria();

            //Devolviendo el valor de los datos en formato JSON con un 200
            return Ok(datos);
        }

        //====  Endpoint 2: Top 5 Clientes
        [HttpGet]
        [Route("top-clientes")]
        public IHttpActionResult GetTopClientes()
        {
            List<ReporteTopCliente> datos = _cuboService.GetTop5Clientes();
            return Ok(datos);
        }

        //====  Endpoint 3: Ventas Mensuales 2025   ====
        [HttpGet]
        [Route("ventas-mensuales")]
        public IHttpActionResult GetVentasMensuales()
        {
            List<ReporteVentaMes> datos = _cuboService.GetVentasMensuales2025();
            return Ok(datos);
        }
    }
}