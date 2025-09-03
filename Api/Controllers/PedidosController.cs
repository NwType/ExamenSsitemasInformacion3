using Aplication.DTOS;
using Aplication.UseCase;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly CrearPedidoUseCase _crearPedidoUseCase;

        public PedidosController(CrearPedidoUseCase crearPedidoUseCase)
        {
            _crearPedidoUseCase = crearPedidoUseCase;
        }

        [HttpPost]
        public async Task<ActionResult<PedidoDTO>> Post([FromBody] CrearPedidoCommand command)
        {
            try
            {
                var pedidoDto = await _crearPedidoUseCase.Execute(command);
                return CreatedAtAction(nameof(Post), new { uid = pedidoDto.Uid }, pedidoDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
