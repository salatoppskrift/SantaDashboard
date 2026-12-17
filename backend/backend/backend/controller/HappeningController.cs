using backend.data;
using backend.DTO;
using backend.models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace backend.controller
{
    [ApiController]
    [Route("api/happenings")]
    public class HappeningController(Database database) : ControllerBase
    {
       private readonly Database _database = database;

        [HttpGet]
        public async Task<ActionResult<List<Happenings>>> GetHappenings()
        {
            using var connection = _database.CreateConnection();
            var happenings = await connection.QueryAsync<Happenings>("SELECT * FROM Happenings ORDER BY Date DESC");
            return Ok(happenings.ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Happenings>> GetHappening(string id)
        {
            using var connection = _database.CreateConnection();

            var happening = await connection.QueryFirstOrDefaultAsync<Happenings>(
                "SELECT * FROM Happenings WHERE Id = @Id",
                new { Id = id });

            if (happening == null)
            {
                return NotFound();
            }

            return Ok(happening);
        }

        [HttpGet("Child/{childId}")]
        public async Task<ActionResult<List<Happenings>>> GetHappeningsByChild(string childId)
        {
            using var connection = _database.CreateConnection();
            var happenings = await connection.QueryAsync<Happenings>("SELECT * FROM Happenings WHERE ChildId = @ChildId ORDER BY Date DESC", new { ChildId = childId });
            return Ok(happenings.ToList());
        }

        [HttpPost]
        public async Task<ActionResult<Happenings>> CreateHappening(HappeningDto dto)
        {
            using var connection = _database.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            var childExists = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Children WHERE Id = @ChildId", new { dto.ChildId }, transaction);

            if (childExists == 0)
            {
                transaction.Rollback();
                return BadRequest($"Child with Id {dto.ChildId} does not exist.");
            }

            var happening = new Happenings
            {
                Name = dto.Name,
                Description = dto.Description,
                Date = dto.Date!.Value,
                Good = dto.Good!.Value,
                ChildId = dto.ChildId
            };

            await connection.ExecuteAsync(
                "INSERT INTO Happenings (Id, Name, Description, Date, Good, ChildId) VALUES (@Id, @Name, @Description, @Date, @Good, @ChildId)",
                happening,
                transaction
            );

            await UpdateChildScore(connection, transaction, happening.ChildId);

            transaction.Commit();
            return CreatedAtAction(nameof(GetHappening), new { id = happening.Id }, happening);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Happenings>> UpdateHappening(
            string id, HappeningDto dto)
        {
            using var connection = _database.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            var happening = await connection.QueryFirstOrDefaultAsync<Happenings>(
                "SELECT * FROM Happenings WHERE Id = @Id",
                new { Id = id },
                transaction);

            if (happening == null)
            {
                return NotFound();
            }

            if (happening.ChildId != dto.ChildId)
            {
                return BadRequest("Hendelsen tilhører et annet barn.");
            }

            happening.Name = dto.Name;
            happening.Description = dto.Description;
            happening.Date = dto.Date!.Value;
            happening.Good = dto.Good!.Value;

            await connection.ExecuteAsync(
                """
                UPDATE Happenings
                SET Name = @Name,
                    Description = @Description,
                    Date = @Date,
                    Good = @Good
                WHERE Id = @Id
                """,
                happening,
                transaction);

            await UpdateChildScore(connection, transaction, happening.ChildId);

            transaction.Commit();

            return Ok(happening);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteHappening(string id)
        {
            using var connection = _database.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            var happening = await connection.QueryFirstOrDefaultAsync<Happenings>(
                "SELECT * FROM Happenings WHERE Id = @Id",
                new { Id = id },
                transaction);

            if (happening == null)
            {
                return NotFound();
            }

            await connection.ExecuteAsync(
                "DELETE FROM Happenings WHERE Id = @Id",
                new { Id = id },
                transaction);

            await UpdateChildScore(connection, transaction, happening.ChildId);

            transaction.Commit();

            return NoContent();
        }

        // Beregn barnets gjennomsnitt og snillhetsstatus
        private static async Task UpdateChildScore(
            IDbConnection connection,
            IDbTransaction transaction,
            string childId)
        {
            int points = await connection.ExecuteScalarAsync<int>(
                """
                SELECT COALESCE(SUM(Good), 0)
                From Happenings
                WHERE ChildId = @ChildId
                """,
                new { ChildId = childId },
                transaction);

            points = Math.Clamp(points, -10, 10);

            int? good = null;

            if (points < 0)
            {
                good = 1;
            }
            else if (points > 0)
            {
                good = 2;
            }

            await connection.ExecuteAsync(
                """
                UPDATE Children
                SET Points = @Points, Good = @Good
                WHERE Id = @ChildId
                """,
                new
                {
                    Points = points,
                    Good = good,
                    ChildId = childId
                },
                transaction);
        }
    }
}
