using Microsoft.AspNetCore.Mvc;
using ProduccionBackDe0.Domain.Models;
using ProduccionBackDe0.Services;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApiProduccionDe0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentController : ControllerBase
    {
        private IComponentService _componentService;

        public ComponentController(IComponentService service)
        {
            _componentService = service;
        }

        // GET: api/<ComponentController>
        [HttpGet]
        public IActionResult Get()//Funciona
        {
            try
            {   
                return Ok(_componentService.GetAll());
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
            
            
        }

        // GET api/<ComponentController>/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)//Funciona
        {
            try
            {
                return Ok(_componentService.GetById(id));
            }
            catch (Exception ex)
            {

                return StatusCode(404,ex.Message);
            }
            
        }

        // POST api/<ComponentController>
        [HttpPost]
        public IActionResult Post([FromBody] Componente componente)//Funciona
        {
            try
            {
                 _componentService.Save(componente);
                return Ok("Componente creado con exito");
                
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
            
        }

        // PUT api/<ComponentController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Componente componente)//Funciona
        {
            try
            {
                if (id != componente.Codigo)
                {
                    return BadRequest("El ID del componente no coincide con el ID de la URL.");

                }
                _componentService.Save(componente);
                return Ok(new { mensaje = "Producto actualizado correctamente" });
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
            

        }

        // DELETE api/<ComponentController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)//Funciona
        {
            try
            {
                if (id > 0)
                {
                    _componentService.Delete(id);
                }
                else
                {
                    return BadRequest("El ID del componente no puede ser menor o igual a cero.");

                }
                return Ok(new { mensaje = "Producto eliminado correctamente" });
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
            

        }
    }
}
