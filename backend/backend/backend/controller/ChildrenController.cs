using backend.data;
using backend.DTO;
using backend.models;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace backend.controller
{

    [ApiController]
    [Route("api/children")]
    public class ChildrenController : ControllerBase
    {
        private readonly Database _database;
        public ChildrenController(Database database)
        {
            _database = database;
        }

        [HttpGet]
        public async Task<ActionResult<List<Child>>> GetChildren()
        {
            using var connection = _database.CreateConnection();
            var children = await connection.QueryAsync<Child>("SELECT * FROM Children");
            return Ok(children.ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Child>> GetChild(string id)
        {
            using var connection = _database.CreateConnection();
            var child = await connection.QueryFirstOrDefaultAsync<Child>("SELECT * FROM Children WHERE Id = @Id", new { Id = id });
            if (child == null)
            {
                return NotFound();
            }
            return Ok(child);
        }

        [HttpPost]
        public async Task<ActionResult<Child>> CreateChild(ChildDto dto)
        {
            using var connection = _database.CreateConnection();

            var child = new Child
            {
                Id = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Age = dto.Age,
                Country = dto.Country,
                Points = dto.Points,
                Good = dto.Good
            };

            await connection.ExecuteAsync(
                """
        INSERT INTO Children (Id, Name, Age, Country, Points, Good)
        VALUES (@Id, @Name, @Age, @Country, @Points, @Good)
        """, child);

            return CreatedAtAction(nameof(GetChild), new { id = child.Id }, child);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Child>> UpdateChild(string id, ChildDto dto)
        {
            using var connection = _database.CreateConnection();
            var child = new Child
            {
                Id = id,
                Name = dto.Name,
                Age = dto.Age,
                Country = dto.Country,
                Points = dto.Points,
                Good = dto.Good
            };
            var rowsAffected = await connection.ExecuteAsync(
                "UPDATE Children SET Name = @Name, Age = @Age, Country = @Country, Points = @Points, Good = @Good WHERE Id = @Id", child);
            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return Ok(child);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteChild(string id)
        {
            using var connection = _database.CreateConnection();
            var rowsAffected = await connection.ExecuteAsync("DELETE FROM Children WHERE Id = @Id", new { Id = id });
            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
