using Microsoft.AspNetCore.Mvc;
using Service.DTO;
using Service.IService;

namespace Article.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticleService _articleService;
        private readonly ILogger<ArticlesController> _logger;

        public ArticlesController(IArticleService articleService, ILogger<ArticlesController> logger)
        {
            _articleService = articleService;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les articles
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ArticleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetAll()
        {
            var articles = await _articleService.GetAllAsync();
            return Ok(articles);
        }

        /// <summary>
        /// Récupère les articles avec pagination et filtres
        /// </summary>
        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResult<ArticleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ArticleDto>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? categorieId = null,
            [FromQuery] bool? enAlerte = null)
        {
            var (items, totalCount) = await _articleService.GetPagedAsync(
                pageNumber, pageSize, searchTerm, categorieId, enAlerte);

            var result = new PagedResult<ArticleDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Ok(result);
        }

        /// <summary>
        /// Récupère un article par son ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ArticleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArticleDto>> GetById(int id)
        {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null)
                return NotFound(new { message = $"Article avec ID {id} non trouvé" });

            return Ok(article);
        }

        /// <summary>
        /// Récupère un article par son code
        /// </summary>
        [HttpGet("code/{code}")]
        [ProducesResponseType(typeof(ArticleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArticleDto>> GetByCode(string code)
        {
            var article = await _articleService.GetByCodeAsync(code);
            if (article == null)
                return NotFound(new { message = $"Article avec code '{code}' non trouvé" });

            return Ok(article);
        }

        /// <summary>
        /// Crée un nouvel article
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ArticleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ArticleDto>> Create([FromBody] ArticleCreateDto dto)
        {
            try
            {
                var article = await _articleService.CreateAsync(dto);
                return CreatedAtAction(
                    nameof(GetById), 
                    new { id = article.Id }, 
                    article);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la création d'un article");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Met à jour un article existant
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ArticleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArticleDto>> Update(int id, [FromBody] ArticleUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID du body" });

            try
            {
                var article = await _articleService.UpdateAsync(dto);
                return Ok(article);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la mise à jour de l'article {Id}", id);
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Supprime (désactive) un article
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _articleService.DeleteAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la suppression de l'article {Id}", id);
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les articles en alerte de stock
        /// </summary>
        [HttpGet("alertes/en-alerte")]
        [ProducesResponseType(typeof(IEnumerable<ArticleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetArticlesEnAlerte()
        {
            var articles = await _articleService.GetArticlesEnAlerteAsync();
            return Ok(articles);
        }

        /// <summary>
        /// Récupère les articles en rupture de stock
        /// </summary>
        [HttpGet("alertes/en-rupture")]
        [ProducesResponseType(typeof(IEnumerable<ArticleDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetArticlesEnRupture()
        {
            var articles = await _articleService.GetArticlesEnRuptureAsync();
            return Ok(articles);
        }

        /// <summary>
        /// Récupère les statistiques du stock
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(StockStatisticsDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<StockStatisticsDto>> GetStatistics()
        {
            var stats = await _articleService.GetStatisticsAsync();
            return Ok(stats);
        }

        /// <summary>
        /// Vérifie si un code existe déjà
        /// </summary>
        [HttpGet("exists/{code}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> CodeExists(string code)
        {
            var exists = await _articleService.CodeExistsAsync(code);
            return Ok(exists);
        }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
