using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProduccionBackDe0.Domain.Models;
using ProduccionBackDe0.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiProduccionDe0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdenesController : ControllerBase
    {
        private readonly IOrdenService _ordenService;

        

        public OrdenesController(IOrdenService service)
        {
            _ordenService = service;
        }

        // GET: api/<OrdenesController>
        [HttpGet]
        public  async Task<IActionResult> Get(DateOnly fecha,string estado)//Filtra por fecha mayor o igual a la proporcionada y el estado solicitado
        {
            try
            {
                var ordenes = await _ordenService.GetAll();
                var ordenesFiltradas = ordenes
                    .Where(o => o.Estado == estado && fecha <= o.Fecha)
                    .ToList();

                if (ValidarOrden(fecha, estado, ordenesFiltradas))
                {
                    return Ok(ordenesFiltradas);
                }
                else
                {
                    return BadRequest("No hay órdenes con el estado solicitado y fecha mayor o igual a la proporcionada.");
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Ha ocurrido un error: "+ex.Message);
            }
            
        }

            private bool ValidarOrden(DateOnly fecha, string estado, List<OrdenesProduccion> ordenes)
            {
                // Valida que la fecha proporcionada sea menor o igual a las fechas de las órdenes filtradas
                // y que el estado coincida con el parámetro recibido
                return ordenes.Any(o => o.Estado == estado && fecha <= o.Fecha);
            }


        // POST api/<OrdenesController>
        [HttpPost]
        public  async Task<IActionResult> Post([FromBody] OrdenesProduccion value)//Cumple con todos los filtros del modelo parcial
        {   if(ValidarFecha(value))
            {   
                if(value.DetallesOrdens == null || value.DetallesOrdens.Count < 2)
                {
                    return BadRequest("El modelo debe tener al menos 2 componentes!");
                }
                if(value.DetallesOrdens.Select(d => d.Componente).Count() != value.DetallesOrdens.Select(d => d.Componente).Distinct().Count())
                {
                    return BadRequest("No se pueden repetir componentes en una orden!");
                }
                var result = await _ordenService.Save(value);
                if (result)
                {
                    return Ok("Orden creada con exito");
                }
                else
                    return BadRequest("No se pudo crear la orden");
            }
            else
            {
                return BadRequest("La fecha de la orden debe ser futura");
            }

        }

        private bool ValidarFecha(OrdenesProduccion value)
        {
            return (value.Fecha > DateOnly.FromDateTime(DateTime.Now));
        }

      

        // DELETE api/<OrdenesController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
             
            var resultad = await _ordenService.Delete(id);
            if (resultad)
            {
                return Ok(new { mensaje = "Orden eliminada correctamente" });
            }
            else
            {
                return BadRequest(new { mensaje = "La orden no existe o ya esta cancelada" });
            }
        }
    }
}
