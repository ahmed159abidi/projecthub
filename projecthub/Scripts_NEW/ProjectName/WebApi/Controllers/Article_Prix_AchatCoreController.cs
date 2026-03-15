using GestCom.Core.ApiParamArticle.Domain.Interfaces.Business;

using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using Microsoft.AspNetCore.Mvc;



namespace GestCom.Core.ApiParamArticle.WebApi.Controllers

{

    [Route("/article-prix-achat")]

    [ApiController]

    public class Article_Prix_AchatController : ControllerBase

    {

        private readonly IArticle_Prix_AchatCoreBusiness _article_Prix_AchatCoreBusiness;

        private readonly ILogger<Article_Prix_AchatController> _logger;



        public Article_Prix_AchatController(

            IArticle_Prix_AchatCoreBusiness article_Prix_AchatCoreBusiness,

            ILogger<Article_Prix_AchatController> logger)

        {

            _article_Prix_AchatCoreBusiness = article_Prix_AchatCoreBusiness;

            _logger = logger;

        }



        /// <summary>

        /// Ajouter Article_Prix_Achat.

        /// </summary>

        /// <param name="article_Prix_AchatCore"></param>

        /// <returns></returns>

        [HttpPost("ajouter")]

        public async Task<ActionResult<bool>> AjouterArticle_Prix_Achat([FromBody] Article_Prix_AchatCore article_Prix_AchatCore)

        {

            var resultat = await _article_Prix_AchatCoreBusiness.AjouterArticle_Prix_AchatAsync(article_Prix_AchatCore);

            return Ok(resultat);

        }



        /// <summary>

        /// Modifier Article_Prix_Achat.

        /// </summary>

        /// <param name="article_Prix_AchatCore"></param>

        /// <returns></returns>

        [HttpPut("modifier")]

        public async Task<ActionResult<bool>> ModifierArticle_Prix_Achat([FromBody] Article_Prix_AchatCore article_Prix_AchatCore)

        {

            var resultat = await _article_Prix_AchatCoreBusiness.ModifierArticle_Prix_AchatAsync(article_Prix_AchatCore);

            return Ok(resultat);

        }



        /// <summary>

        /// Supprimer Article_Prix_Achat.

        /// </summary>

 
        /// <returns></returns>

        [HttpDelete("supprimer")]

        public async Task<ActionResult<bool>> SupprimerArticle_Prix_Achat()

        {

            var resultat = await _article_Prix_AchatCoreBusiness.SupprimerArticle_Prix_AchatAsync();

            return Ok(resultat);

        }



        /// <summary>

        /// Supprimer Article_Prix_Achat par condition.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <returns></returns>

        [HttpPost("supprimer-par-condition")]

        public async Task<ActionResult<bool>> SupprimerArticle_Prix_AchatParCondition([FromBody] CritereRecherche critereRecherche)

        {

            var resultat = await _article_Prix_AchatCoreBusiness.SupprimerArticle_Prix_AchatParConditionAsync(critereRecherche);

            return Ok(resultat);

        }



        /// <summary>

        /// Obtenir Article_Prix_Achat.

        /// </summary>

 
        /// <returns></returns>

        [HttpGet("obtenir")]

        public async Task<ActionResult<Article_Prix_AchatCore>> ObtenirArticle_Prix_AchatPar()

        {

            var resultat = await _article_Prix_AchatCoreBusiness.ObtenirArticle_Prix_AchatParAsync();

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Article_Prix_Achat.

        /// </summary>

        /// <returns></returns>

        [HttpGet("liste")]

        public async Task<ActionResult<List<Article_Prix_AchatCore>>> ListeArticle_Prix_Achat()

        {

            List<Article_Prix_AchatCore> resultat = await _article_Prix_AchatCoreBusiness.ListeArticle_Prix_AchatAsync();

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Article_Prix_Achat par condition.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <returns></returns>

        [HttpPost("liste-par-condition")]

        public async Task<ActionResult<List<Article_Prix_AchatCore>>> ListeArticle_Prix_AchatParCondition([FromBody] CritereRecherche critereRecherche)

        {

            List<Article_Prix_AchatCore> resultat = await _article_Prix_AchatCoreBusiness.ListeArticle_Prix_AchatParConditionAsync(critereRecherche);

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Article_Prix_Achat avec pagination.

        /// </summary>

        /// <param name="pageNumero">NumÃ©ro de la page (commence Ã  1).</param>

        /// <param name="pageTaille">Nombre d'Ã©lÃ©ments par page.</param>

        /// <returns></returns>

        [HttpGet("liste-par-page/{pageNumero}/{pageTaille}")]

        public async Task<ActionResult<ResultatPage<Article_Prix_AchatCore>>> ListeArticle_Prix_AchatParPage([FromRoute] int pageNumero, [FromRoute] int pageTaille)

        {

            var resultat = await _article_Prix_AchatCoreBusiness.ListeArticle_Prix_AchatParPageAsync(pageNumero, pageTaille);

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Article_Prix_Achat par condition avec pagination.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <param name="pageNumero">NumÃ©ro de la page (commence Ã  1).</param>

        /// <param name="pageTaille">Nombre d'Ã©lÃ©ments par page.</param>

        /// <returns></returns>

        [HttpPost("liste-par-condition-par-page/{pageNumero}/{pageTaille}")]

        public async Task<ActionResult<ResultatPage<Article_Prix_AchatCore>>> ListeArticle_Prix_AchatParConditionParPage([FromBody] CritereRecherche critereRecherche, [FromRoute] int pageNumero, [FromRoute] int pageTaille)

        {

            var resultat = await _article_Prix_AchatCoreBusiness.ListeArticle_Prix_AchatParConditionParPageAsync(critereRecherche, pageNumero, pageTaille);

            return Ok(resultat);

        }

    }

}

 
/*
    ============================================================
    INJECTION DE DÃ%PENDANCES â?" copier dans Program.cs
    ============================================================
 
    builder.Services.AddScoped<IArticle_Prix_AchatCoreBusiness, Article_Prix_AchatCoreBusiness>();
    builder.Services.AddScoped<IArticle_Prix_AchatCoreRepository, Article_Prix_AchatCoreRepository>();
 
*/
