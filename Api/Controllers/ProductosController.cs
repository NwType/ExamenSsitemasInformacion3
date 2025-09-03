using Aplication.DTOS;
using Aplication.UseCase;
using Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly CrearProductoUseCase _crearProductoUseCase;
        private readonly IProductoRepository _productoRepository;

        public ProductosController(CrearProductoUseCase crearProductoUseCase, IProductoRepository productoRepository)
        {
            _crearProductoUseCase = crearProductoUseCase;
            _productoRepository = productoRepository;
        }

        [HttpPost]
        public async Task<ActionResult<ProductoDTO>> Post([FromBody] CrearProductoCommand command)
        {
            var productoDto = await _crearProductoUseCase.Execute(command);
            return CreatedAtAction(nameof(GetById), new { uid = productoDto.Uid }, productoDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetAll()
        {
            var productos = await _productoRepository.GetAll();
            return Ok(productos.Select(p => new ProductoDTO
            {
                Uid = p.Uid,
                Nombre = p.Nombre,
                Precio = p.Precio
            }));
        }

        [HttpGet("{uid}")]
        public async Task<ActionResult<ProductoDTO>> GetById(Guid uid)
        {
            var producto = await _productoRepository.GetById(uid);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(new ProductoDTO
            {
                Uid = producto.Uid,
                Nombre = producto.Nombre,
                Precio = producto.Precio
            });
        }
    }
}
