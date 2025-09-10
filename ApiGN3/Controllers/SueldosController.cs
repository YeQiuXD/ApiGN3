using Dapper;
using ApiGN3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;


namespace ApiGN3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SueldosController : ControllerBase
    {
        private readonly IDbConnection _db;
        public SueldosController(IDbConnection db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _db.QueryAsync<Sueldos>(
                "sp_Sueldos_GetAll", commandType: CommandType.StoredProcedure);
            return Ok(result);
        }

        [HttpGet("{claveEmpleado}")]
        public async Task<IActionResult> GetById(string claveEmpleado)
        {
            var sueldo = await _db.QueryFirstOrDefaultAsync<Sueldos>(
                "sp_Sueldos_GetById", new { Clave = claveEmpleado }, commandType: CommandType.StoredProcedure);

            if (sueldo == null)
                return NotFound($"No se encontró sueldo para el empleado {claveEmpleado}");

            return Ok(sueldo);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Sueldos sueldo)
        {
            if (string.IsNullOrWhiteSpace(sueldo.ClaveEmpleado))
                return BadRequest("La clave del empleado es obligatoria");
            if (sueldo.SueldoEmpleado <= 0)
                return BadRequest("El sueldo debe ser mayor a 0");

            try
            {
                await _db.ExecuteAsync("sp_Sueldos_Insert",
                    new
                    {
                        ClaveEmpleado = sueldo.ClaveEmpleado,
                        Sueldo = sueldo.SueldoEmpleado,
                        FormaPago = sueldo.FormaPago
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok(new { mensaje = "Sueldo registrado correctamente" });

            }
            catch (SqlException ex) when (ex.Number == 2627) // PK duplicada
            {
                return Conflict("Ya existe un registro de sueldo para este empleado.");
            }
        }

        [HttpPut("{claveEmpleado}")]
        public async Task<IActionResult> Update(string claveEmpleado, Sueldos sueldo)
        {
            if (sueldo.SueldoEmpleado <= 0)
                return BadRequest("El sueldo debe ser mayor a 0");

            var rows = await _db.ExecuteAsync("sp_Sueldos_Update",
                new
                {
                    ClaveEmpleado = claveEmpleado,
                    Sueldo = sueldo.SueldoEmpleado,
                    FormaPago = sueldo.FormaPago
                },
                commandType: CommandType.StoredProcedure);

            if (rows == 0)
                return NotFound($"No existe registro de sueldo para el empleado {claveEmpleado}");

            return Ok(new {mensaje = "Sueldo actualizado correctamente" });
        }

        [HttpDelete("{claveEmpleado}")]
        public async Task<IActionResult> Delete(string claveEmpleado)
        {
            var rows = await _db.ExecuteAsync(
                "sp_Sueldos_Delete",
                new { ClaveEmpleado = claveEmpleado },
                commandType: CommandType.StoredProcedure);

            if (rows == 0)
                return NotFound($"No existe registro de sueldo para el empleado {claveEmpleado}");

            return Ok(new { mensaje = "Sueldo eliminado correctamente" });

        }
    }
}
