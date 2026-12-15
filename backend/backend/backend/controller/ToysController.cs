using backend.data;
using backend.DTO;
using backend.DTOs;
using backend.models;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace backend.controller
{
    [ApiController]
    [Route("api/toys")]
    public class ToysController(Database database) : ControllerBase
    {
        private readonly Database _database = database;

        [HttpGet]
        public async Task<ActionResult<List<Toy>>> GetToys()
        {
            using var connection = _database.CreateConnection();
            var toys = await connection.QueryAsync<Toy>("SELECT * FROM Toys");
            return Ok(toys.ToList());
        }

        [HttpGet ("{id}")]
        public async Task<ActionResult<Toy>> GetToy(string id)
        {
            using var connection = _database.CreateConnection();
            var toy = await connection.QueryFirstOrDefaultAsync<Toy>("SELECT * FROM Toys WHERE Id = @Id", new { Id = id });
            if (toy == null)
            {
                return NotFound();
            }
            return Ok(toy);
        }

        [HttpGet ("Child/{childId}")]
        public async Task<ActionResult<List<Toy>>> GetToysByChild(string childId)
        {
            using var connection = _database.CreateConnection();
            var toys = await connection.QueryAsync<Toy>("SELECT * FROM Toys WHERE ChildId = @ChildId", new { ChildId = childId });
            return Ok(toys.ToList());
        }

        [HttpPost]
        public async Task<ActionResult<Toy>> CreateToy(ToyDto dto)
        {
            using var connection = _database.CreateConnection();

            var toy = new Toy
            {
                Id = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Priority = dto.Priority,
                Amount = dto.Amount,
                Description = dto.Description ?? string.Empty,
                ChildId = dto.ChildId
            };

            await connection.ExecuteAsync(
                """
        INSERT INTO Toys (Id, Name, Priority, Amount, Description, ChildId)
        VALUES (@Id, @Name, @Priority, @Amount, @Description, @ChildId)
        """, toy);

            return CreatedAtAction(nameof(GetToy), new { id = toy.Id }, toy);
        }

        [HttpPut ("{id}")]
        public async Task<ActionResult<Toy>> UpdateToy(string id, ToyDto dto)
        {
            using var connection = _database.CreateConnection();
            var toy = new Toy
            {
                Id = id,
                Name = dto.Name,
                Priority = dto.Priority,
                Amount = dto.Amount,
                Description = dto.Description ?? string.Empty,
                ChildId = dto.ChildId
            };
            var rowsAffected = await connection.ExecuteAsync(
                "UPDATE Toys SET Name = @Name, Priority = @Priority, Amount = @Amount, Description = @Description, ChildId = @ChildId WHERE Id = @Id", toy);
            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return Ok(toy);
        }

        [HttpDelete ("{id}")]
        public async Task<ActionResult> DeleteToy(string id)
        {
            using var connection = _database.CreateConnection();
            var rowsAffected = await connection.ExecuteAsync(
                "DELETE FROM Toys WHERE Id = @Id", new { Id = id });
            if (rowsAffected == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
