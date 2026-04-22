using Microsoft.AspNetCore.Mvc;
using Service.DTO;
using Service.IService;

namespace Article.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategorieService _categorieService;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategorieService categorieService, ILogger<CategoriesController> logger)
        {
            _categorieService = categorieService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategorieDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CategorieDto>>> GetAll()
        {
            var categories = await _categorieService.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategorieDto>> GetById(int id)
        {
            var categorie = await _categorieService.GetByIdAsync(id);
            if (categorie == null)
                return NotFound(new { message = $"Catégorie avec ID {id} non trouvée" });

            return Ok(categorie);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategorieDto>> Create([FromBody] CategorieCreateDto dto)
        {
            try
            {
                var categorie = await _categorieService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = categorie.Id }, categorie);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la création d'une catégorie");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategorieDto>> Update(int id, [FromBody] CategorieUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID du body" });

            try
            {
                var categorie = await _categorieService.UpdateAsync(dto);
                return Ok(categorie);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la mise à jour de la catégorie {Id}", id);
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _categorieService.DeleteAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la suppression de la catégorie {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("exists/{nom}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> NomExists(string nom)
        {
            var exists = await _categorieService.NomExistsAsync(nom);
            return Ok(exists);
        }
    }
}
