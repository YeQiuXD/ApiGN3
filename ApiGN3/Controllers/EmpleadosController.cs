using Dapper;
using ApiGN3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ApiGN3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IDbConnection _db;
        public EmpleadosController(IDbConnection db) { _db = db; }

      
        [HttpGet]
        public async Task<IEnumerable<Empleados>> GetAll() =>
            await _db.QueryAsync<Empleados>("sp_Empleados_GetAll", commandType: CommandType.StoredProcedure);

        [HttpGet("{clave}")]
        public async Task<Empleados> GetById(string clave) =>
            await _db.QueryFirstOrDefaultAsync<Empleados>("sp_Empleados_GetById",
                new { Clave = clave }, commandType: CommandType.StoredProcedure);

        [HttpPost("auto")]
        public async Task<IActionResult> InsertAuto([FromBody] Empleados model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.NombreEmpleado) || string.IsNullOrWhiteSpace(model.ClaveDepartamento))
                    return BadRequest("Nombre y departamento son obligatorios");

                await _db.ExecuteAsync("sp_Empleados_Insert",
                    new
                    {
                        Nombre = model.NombreEmpleado,
                        FechaIngreso = model.FechaIngreso,
                        FechaNacimiento = model.FechaNacimiento,
                        ClaveDepartamento = model.ClaveDepartamento
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno SQL: {ex.Message}");
            }
        }


        [HttpPut("{clave}")]
        public async Task<IActionResult> Update(string clave, Empleados emp)
        {
            await _db.ExecuteAsync("sp_Empleados_Update",
                new
                {
                    Clave = clave,
                    Nombre = emp.NombreEmpleado,
                    FechaIngreso = emp.FechaIngreso,
                    FechaNacimiento = emp.FechaNacimiento,
                    ClaveDepartamento = emp.ClaveDepartamento
                },
                commandType: CommandType.StoredProcedure);

            return Ok();
        }


        [HttpDelete("{clave}")]
        public async Task<IActionResult> Delete(string clave)
        {
            await _db.ExecuteAsync("sp_Empleados_Delete", new { Clave = clave }, commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}