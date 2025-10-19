using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PessoaCRUD.API.Data;
using PessoaCRUD.API.Models;

namespace PessoaCRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PessoasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PessoasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetPessoas(
            [FromQuery] string? nome = null,
            [FromQuery] string? cpf = null,
            [FromQuery] string? cidade = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _context.Pessoas.AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(p => p.Nome.Contains(nome));
            }

            if (!string.IsNullOrEmpty(cpf))
            {
                query = query.Where(p => p.Cpf.Contains(cpf));
            }

            if (!string.IsNullOrEmpty(cidade))
            {
                query = query.Where(p => p.Cidade.Contains(cidade));
            }

            // Paginação
            var totalCount = await query.CountAsync();
            var pessoas = await query
                .OrderBy(p => p.Nome)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Page", page.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return Ok(pessoas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pessoa>> GetPessoa(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);

            if (pessoa == null)
            {
                return NotFound();
            }

            return Ok(pessoa);
        }

        [HttpPost]
        public async Task<ActionResult<Pessoa>> PostPessoa([FromBody] Pessoa pessoa)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar se CPF já existe
            if (await _context.Pessoas.AnyAsync(p => p.Cpf == pessoa.Cpf))
            {
                return BadRequest(new { message = "CPF já cadastrado" });
            }

            // Verificar se Email já existe
            if (await _context.Pessoas.AnyAsync(p => p.Email == pessoa.Email))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            pessoa.DataCriacao = DateTime.Now;
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPessoa), new { id = pessoa.Id }, pessoa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPessoa(int id, [FromBody] Pessoa pessoa)
        {
            if (id != pessoa.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar se CPF já existe em outro registro
            if (await _context.Pessoas.AnyAsync(p => p.Cpf == pessoa.Cpf && p.Id != id))
            {
                return BadRequest(new { message = "CPF já cadastrado" });
            }

            // Verificar se Email já existe em outro registro
            if (await _context.Pessoas.AnyAsync(p => p.Email == pessoa.Email && p.Id != id))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            var existingPessoa = await _context.Pessoas.FindAsync(id);
            if (existingPessoa == null)
            {
                return NotFound();
            }

            // Manter a data de criação original
            pessoa.DataCriacao = existingPessoa.DataCriacao;
            pessoa.DataAtualizacao = DateTime.Now;

            _context.Entry(existingPessoa).CurrentValues.SetValues(pessoa);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PessoaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePessoa(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa == null)
            {
                return NotFound();
            }

            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PessoaExists(int id)
        {
            return _context.Pessoas.Any(e => e.Id == id);
        }
    }
}
