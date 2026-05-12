using Microsoft.AspNetCore.Mvc;
using Inventario.SI.Models;
using System.Collections.Generic;
using System.Linq;

namespace Inventario.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        
        private static List<Producto> listaProductos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop Dell", Precio = 450000, Cantidad = 10 },
            new Producto { Id = 2, Nombre = "Mouse Inalámbrico", Precio = 15000, Cantidad = 50 }
        };

        
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(listaProductos); 
        }

        
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var producto = listaProductos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return NotFound(); 
            }
            return Ok(producto); 
        }

        
        [HttpPost]
        public IActionResult Post([FromBody] Producto nuevoProducto)
        {
            if (ModelState.IsValid)
            {
                nuevoProducto.Id = listaProductos.Max(p => p.Id) + 1; 
                listaProductos.Add(nuevoProducto);
                return Ok(nuevoProducto); 
            }
            return BadRequest(ModelState); 
        }

        
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Producto productoActualizado)
        {
            var productoExistente = listaProductos.FirstOrDefault(p => p.Id == id);
            if (productoExistente == null)
            {
                return NotFound();
            }

            
            productoExistente.Nombre = productoActualizado.Nombre;
            productoExistente.Precio = productoActualizado.Precio;
            productoExistente.Cantidad = productoActualizado.Cantidad;

            return Ok(productoExistente);
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var producto = listaProductos.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                listaProductos.Remove(producto);
                return Ok(); 
            }
            return NotFound();
        }
    }
}
