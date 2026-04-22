using Microsoft.AspNetCore.Mvc;
using Service.DTO;
using Service.IService;

namespace Stock.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MouvementsStockController : ControllerBase
    {
        private readonly IMouvementStockService _mouvementService;
        private readonly ILogger<MouvementsStockController> _logger;

        public MouvementsStockController(IMouvementStockService mouvementService, ILogger<MouvementsStockController> logger)
        {
            _mouvementService = mouvementService;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les mouvements de stock
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<MouvementStockDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MouvementStockDto>>> GetAll()
        {
            var mouvements = await _mouvementService.GetAllAsync();
            return Ok(mouvements);
        }

        /// <summary>
        /// Récupère un mouvement par son ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MouvementStockDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MouvementStockDto>> GetById(int id)
        {
            var mouvement = await _mouvementService.GetByIdAsync(id);
            if (mouvement == null)
                return NotFound(new { message = $"Mouvement avec ID {id} non trouvé" });

            return Ok(mouvement);
        }

        /// <summary>
        /// Récupère les mouvements d'un article spécifique
        /// </summary>
        [HttpGet("article/{articleId}")]
        [ProducesResponseType(typeof(IEnumerable<MouvementStockDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MouvementStockDto>>> GetByArticle(int articleId)
        {
            var mouvements = await _mouvementService.GetByArticleAsync(articleId);
            return Ok(mouvements);
        }

        /// <summary>
        /// Récupère les mouvements dans une plage de dates
        /// </summary>
        [HttpGet("date-range")]
        [ProducesResponseType(typeof(IEnumerable<MouvementStockDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MouvementStockDto>>> GetByDateRange(
            [FromQuery] DateTime debut,
            [FromQuery] DateTime fin)
        {
            var mouvements = await _mouvementService.GetByDateRangeAsync(debut, fin);
            return Ok(mouvements);
        }

        /// <summary>
        /// Crée un nouveau mouvement de stock (entrée, sortie ou ajustement)
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(MouvementStockDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MouvementStockDto>> Create([FromBody] MouvementStockCreateDto dto)
        {
            try
            {
                var mouvement = await _mouvementService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = mouvement.Id }, mouvement);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la création d'un mouvement de stock");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Effectue une entrée de stock
        /// </summary>
        [HttpPost("entree")]
        [ProducesResponseType(typeof(MouvementStockDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MouvementStockDto>> EntreeStock(
            [FromQuery] int articleId,
            [FromQuery] int quantite,
            [FromQuery] string? motif = null,
            [FromQuery] string? referenceDocument = null)
        {
            var dto = new MouvementStockCreateDto
            {
                ArticleId = articleId,
                TypeMouvement = "ENTREE",
                Quantite = quantite,
                Motif = motif ?? "Entrée de stock",
                ReferenceDocument = referenceDocument
            };

            try
            {
                var mouvement = await _mouvementService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = mouvement.Id }, mouvement);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de l'entrée de stock");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Effectue une sortie de stock
        /// </summary>
        [HttpPost("sortie")]
        [ProducesResponseType(typeof(MouvementStockDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MouvementStockDto>> SortieStock(
            [FromQuery] int articleId,
            [FromQuery] int quantite,
            [FromQuery] string? motif = null,
            [FromQuery] string? referenceDocument = null)
        {
            var dto = new MouvementStockCreateDto
            {
                ArticleId = articleId,
                TypeMouvement = "SORTIE",
                Quantite = quantite,
                Motif = motif ?? "Sortie de stock",
                ReferenceDocument = referenceDocument
            };

            try
            {
                var mouvement = await _mouvementService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = mouvement.Id }, mouvement);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de la sortie de stock");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Effectue un ajustement de stock
        /// </summary>
        [HttpPost("ajustement")]
        [ProducesResponseType(typeof(MouvementStockDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MouvementStockDto>> AjustementStock(
            [FromQuery] int articleId,
            [FromQuery] int nouvelleQuantite,
            [FromQuery] string? motif = null)
        {
            var dto = new MouvementStockCreateDto
            {
                ArticleId = articleId,
                TypeMouvement = "AJUSTEMENT",
                Quantite = nouvelleQuantite,
                Motif = motif ?? "Ajustement d'inventaire"
            };

            try
            {
                var mouvement = await _mouvementService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = mouvement.Id }, mouvement);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors de l'ajustement de stock");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les alertes de stock
        /// </summary>
        [HttpGet("alertes")]
        [ProducesResponseType(typeof(IEnumerable<StockAlerteDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StockAlerteDto>>> GetAlertes(
            [FromQuery] bool? nonLuesOnly = null)
        {
            var alertes = await _mouvementService.GetAlertesAsync(nonLuesOnly);
            return Ok(alertes);
        }

        /// <summary>
        /// Marque une alerte comme lue
        /// </summary>
        [HttpPost("alertes/{alerteId}/lire")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarquerAlerteCommeLue(int alerteId)
        {
            try
            {
                await _mouvementService.MarquerAlerteCommeLueAsync(alerteId);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erreur lors du marquage de l'alerte {AlerteId}", alerteId);
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Récupère le résumé des mouvements sur une période
        /// </summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(StockMovementSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<StockMovementSummaryDto>> GetMovementSummary(
            [FromQuery] DateTime debut,
            [FromQuery] DateTime fin)
        {
            var summary = await _mouvementService.GetMovementSummaryAsync(debut, fin);
            return Ok(summary);
        }
    }
}
