using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WrestlingAPIGit.Models;

namespace WrestlingAPIGit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : ControllerBase
    {
        public static List<Match> _matches = new()
        {
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "John Cena",
                PlayerTwoName = "The Undertaker",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 15,
                PlayerTwoScore = 20,
                WinnerName = "The Undertaker",
                MatchWeight = 220,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-10)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Rey Mysterio",
                PlayerTwoName = "Eddie Guerrero",
                PlayerOneCountry = "Mexico",
                PlayerTwoCountry = "Mexico",
                PlayerOneScore = 18,
                PlayerTwoScore = 16,
                WinnerName = "Rey Mysterio",
                MatchWeight = 180,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-7)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Brock Lesnar",
                PlayerTwoName = "Kurt Angle",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 0,
                PlayerTwoScore = 0,
                WinnerName = null,
                MatchWeight = 250,
                IsFinished = false,
                DueDate = DateTime.UtcNow.AddDays(3)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Triple H",
                PlayerTwoName = "Shawn Michaels",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 22,
                PlayerTwoScore = 25,
                WinnerName = "Shawn Michaels",
                MatchWeight = 210,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-2)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Stone Cold",
                PlayerTwoName = "The Rock",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 30,
                PlayerTwoScore = 28,
                WinnerName = "Stone Cold",
                MatchWeight = 230,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-1)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "CM Punk",
                PlayerTwoName = "Randy Orton",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 0,
                PlayerTwoScore = 0,
                WinnerName = null,
                MatchWeight = 200,
                IsFinished = false,
                DueDate = DateTime.UtcNow.AddDays(5)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "AJ Styles",
                PlayerTwoName = "Samoa Joe",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "Samoa",
                PlayerOneScore = 12,
                PlayerTwoScore = 14,
                WinnerName = "Samoa Joe",
                MatchWeight = 205,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-4)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Roman Reigns",
                PlayerTwoName = "Seth Rollins",
                PlayerOneCountry = "USA",
                PlayerTwoCountry = "USA",
                PlayerOneScore = 0,
                PlayerTwoScore = 0,
                WinnerName = null,
                MatchWeight = 240,
                IsFinished = false,
                DueDate = DateTime.UtcNow.AddDays(7)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Edge",
                PlayerTwoName = "Chris Jericho",
                PlayerOneCountry = "Canada",
                PlayerTwoCountry = "Canada",
                PlayerOneScore = 19,
                PlayerTwoScore = 21,
                WinnerName = "Chris Jericho",
                MatchWeight = 215,
                IsFinished = true,
                DueDate = DateTime.UtcNow.AddDays(-6)
            },
            new Match
            {
                Id = Guid.NewGuid(),
                PlayerOneName = "Finn Bálor",
                PlayerTwoName = "Kevin Owens",
                PlayerOneCountry = "Ireland",
                PlayerTwoCountry = "Canada",
                PlayerOneScore = 0,
                PlayerTwoScore = 0,
                WinnerName = null,
                MatchWeight = 195,
                IsFinished = false,
                DueDate = DateTime.UtcNow.AddDays(12)
            }
        };


        [HttpGet]
        public ActionResult<IEnumerable<Match>> GetMatches([FromQuery] string? filter)
        {
            IEnumerable<Match> matches = _matches;

            if (!string.IsNullOrWhiteSpace(filter))
            {
                filter = filter.ToLowerInvariant();

                matches = filter switch
                {
                    "finished" => _matches.Where(m => m.IsFinished),
                    "upcoming" => _matches.Where(m => !m.IsFinished),
                    _ => Enumerable.Empty<Match>() // return empty if filter is invalid
                };
            }

            return Ok(matches.OrderBy(m => m.DueDate).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatch([FromBody] CreateMatchDto createMatchDto)
        {
            Match newMatch = new()
            {
                Id = Guid.NewGuid(),
                PlayerOneName = createMatchDto.PlayerOneName,
                PlayerTwoName = createMatchDto.PlayerTwoName,
                PlayerOneCountry = createMatchDto.PlayerOneCountry,
                PlayerTwoCountry = createMatchDto.PlayerTwoCountry,
                MatchWeight = createMatchDto.MatchWeight,
                DueDate = createMatchDto.DueDate,
            };

            _matches.Add(newMatch);
            return CreatedAtAction(nameof(GetMatches), new { id = newMatch.Id }, newMatch);
        }


        [HttpPut("{id}/finish")]
        public async Task<IActionResult> UpdateMatch(Guid id, [FromBody] UpdateMatchDto updateMatchDto)
        {
            var match = _matches.FirstOrDefault(m => m.Id == id);
            if (match == null)
            {
                return NotFound();
            }

            if (match.IsFinished)
            {
                return BadRequest(new
                {
                    Message = "Match is already finished",
                    StatusCode = 400,
                    Success = false,
                });
            }


            match.PlayerOneScore = updateMatchDto.PlayerOneScore;
            match.PlayerTwoScore = updateMatchDto.PlayerTwoScore;


            match.WinnerName = updateMatchDto.PlayerOneScore > updateMatchDto.PlayerTwoScore
                ? match.PlayerOneName
                : updateMatchDto.PlayerTwoScore > updateMatchDto.PlayerOneScore
                    ? match.PlayerTwoName
                    : "Draw";

            match.IsFinished = true;
            return Ok(new
            {
                Message = "Match updated successfully",
                StatusCode = 200,
                Success = true,
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Invalid GUID format");
            var match = _matches.FirstOrDefault(match => match.Id == id);
            if (match == null) return NotFound();
            _matches.Remove(match);
            return NoContent(); // 204 =>  no content status code
        }
    }
}
