using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberRepository _repository;

        public MembersController(IMemberRepository repository)
        {
            _repository = repository;
        }

        // ✅ GET: api/Members
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Member>>> GetMembers()
        {
            return Ok(await _repository.GetAllAsync());
        }

        // ✅ GET: api/Members/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Member>> GetMember(int id)
        {
            var member = await _repository.GetByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        // ✅ POST: api/Members
        [HttpPost]
        public async Task<ActionResult<Member>> PostMember(CreateMember member)
        {
            //var created = await _repository.AddAsync(member);
            //return CreatedAtAction(nameof(GetMember), new { id = created.Id }, created);

            var newMember = new Member
            {
               Name= member.Name,
               Email= member.Email
            };
            await _repository.AddAsync(newMember);
            return Ok(newMember);
        }

        // ✅ PUT: api/Members/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMember(int id, Member member)
        {
            if (id != member.Id) return BadRequest();

            var updated = await _repository.UpdateAsync(member);
            if (updated == null) return NotFound();

            return NoContent();
        }

        // ✅ DELETE: api/Members/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
