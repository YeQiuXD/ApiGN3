
using Dapper;
using ApiGN3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApiGN3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentosController : ControllerBase
    {
        private readonly IDbConnection _db;
        public DepartamentosController(IDbConnection db) { _db = db; }


        [HttpGet("testdb")]
        public IActionResult TestDbConnection()
        {
            try
            {
                _db.Open();
                _db.Close();
                return Ok("jala!");
            }
            catch (Exception ex)
            {
                return BadRequest($"no jala : {ex.Message}");
            }
        }




        [HttpGet]
        public async Task<IEnumerable<Departamentos>> GetAll() =>
            await _db.QueryAsync<Departamentos>("sp_Departamentos_GetAll", commandType: CommandType.StoredProcedure);

        [HttpGet("{clave}")]
        public async Task<Departamentos> GetById(string clave) =>
            await _db.QueryFirstOrDefaultAsync<Departamentos>("sp_Departamentos_GetById",
                new { Clave = clave }, commandType: CommandType.StoredProcedure);

        [HttpPost]
        public async Task<IActionResult> Insert(Departamentos dept)
        {
            if (string.IsNullOrWhiteSpace(dept.DescripcionDepartamento))
                return BadRequest("La descripción es obligatoria");

            // Verificar siexiste 
            var existe = await _db.QueryFirstOrDefaultAsync<Departamentos>(
                "SELECT * FROM CatalogoDepartamentos WHERE DescripcionDepartamento = @Descripcion",
                new { Descripcion = dept.DescripcionDepartamento });

            if (existe != null)
                return Conflict($"Ya existe un departamento con la descripción '{dept.DescripcionDepartamento}'.");

            // Insertar si no existe
            await _db.ExecuteAsync("sp_Departamentos_Insert",
                new { Descripcion = dept.DescripcionDepartamento },
                commandType: CommandType.StoredProcedure);

            return Ok("Departamento agregado correctamente");
        }



        [HttpPut("{clave}")]
        public async Task<IActionResult> Update(string clave, Departamentos dept)
        {
            await _db.ExecuteAsync("sp_Departamentos_Update",
                new { Clave = clave, Descripcion = dept.DescripcionDepartamento }, commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("{clave}")]
        public async Task<IActionResult> Delete(string clave)
        {
            try
            {
                await _db.ExecuteAsync("sp_Departamentos_Delete",
                    new { Clave = clave }, commandType: CommandType.StoredProcedure);
                return Ok();
            }
            catch (SqlException ex)
            {
                return BadRequest($"Error al eliminar el departamento"); ;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error del servidor: {ex.Message}");

            }
        }
    }
}

