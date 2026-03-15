using GestCom.Core.ApiParamArticle.Domain.Interfaces.Business;

using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using Microsoft.AspNetCore.Mvc;



namespace GestCom.Core.ApiParamArticle.WebApi.Controllers

{

    [Route("/article-prix-achat")]

    [ApiController]

    public class SocieteController : ControllerBase

    {

        private readonly ISocieteCoreBusiness _societeCoreBusiness;

        private readonly ILogger<SocieteController> _logger;



        public SocieteController(

            ISocieteCoreBusiness societeCoreBusiness,

            ILogger<SocieteController> logger)

        {

            _societeCoreBusiness = societeCoreBusiness;

            _logger = logger;

        }



        /// <summary>

        /// Ajouter Societe.

        /// </summary>

        /// <param name="societeCore"></param>

        /// <returns></returns>

        [HttpPost("ajouter")]

        public async Task<ActionResult<bool>> AjouterSociete([FromBody] SocieteCore societeCore)

        {

            var resultat = await _societeCoreBusiness.AjouterSocieteAsync(societeCore);

            return Ok(resultat);

        }



        /// <summary>

        /// Modifier Societe.

        /// </summary>

        /// <param name="societeCore"></param>

        /// <returns></returns>

        [HttpPut("modifier")]

        public async Task<ActionResult<bool>> ModifierSociete([FromBody] SocieteCore societeCore)

        {

            var resultat = await _societeCoreBusiness.ModifierSocieteAsync(societeCore);

            return Ok(resultat);

        }



        /// <summary>

        /// Supprimer Societe.

        /// </summary>

        /// <param name="id"></param>

        /// <returns></returns>

        [HttpDelete("supprimer/id/{id}")]

        public async Task<ActionResult<bool>> SupprimerSociete([FromRoute] string id)

        {

            var resultat = await _societeCoreBusiness.SupprimerSocieteAsync(id);

            return Ok(resultat);

        }



        /// <summary>

        /// Supprimer Societe par condition.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <returns></returns>

        [HttpPost("supprimer-par-condition")]

        public async Task<ActionResult<bool>> SupprimerSocieteParCondition([FromBody] CritereRecherche critereRecherche)

        {

            var resultat = await _societeCoreBusiness.SupprimerSocieteParConditionAsync(critereRecherche);

            return Ok(resultat);

        }



        /// <summary>

        /// Obtenir Societe.

        /// </summary>

        /// <param name="id"></param>

        /// <returns></returns>

        [HttpGet("obtenir/id/{id}")]

        public async Task<ActionResult<SocieteCore>> ObtenirSocieteParid([FromRoute] string id)

        {

            var resultat = await _societeCoreBusiness.ObtenirSocieteParidAsync(id);

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Societe.

        /// </summary>

        /// <returns></returns>

        [HttpGet("liste")]

        public async Task<ActionResult<List<SocieteCore>>> ListeSociete()

        {

            List<SocieteCore> resultat = await _societeCoreBusiness.ListeSocieteAsync();

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Societe par condition.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <returns></returns>

        [HttpPost("liste-par-condition")]

        public async Task<ActionResult<List<SocieteCore>>> ListeSocieteParCondition([FromBody] CritereRecherche critereRecherche)

        {

            List<SocieteCore> resultat = await _societeCoreBusiness.ListeSocieteParConditionAsync(critereRecherche);

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Societe avec pagination.

        /// </summary>

        /// <param name="pageNumero">NumÃ©ro de la page (commence Ã  1).</param>

        /// <param name="pageTaille">Nombre d'Ã©lÃ©ments par page.</param>

        /// <returns></returns>

        [HttpGet("liste-par-page/{pageNumero}/{pageTaille}")]

        public async Task<ActionResult<ResultatPage<SocieteCore>>> ListeSocieteParPage([FromRoute] int pageNumero, [FromRoute] int pageTaille)

        {

            var resultat = await _societeCoreBusiness.ListeSocieteParPageAsync(pageNumero, pageTaille);

            return Ok(resultat);

        }



        /// <summary>

        /// Liste Societe par condition avec pagination.

        /// </summary>

        /// <param name="critereRecherche"></param>

        /// <param name="pageNumero">NumÃ©ro de la page (commence Ã  1).</param>

        /// <param name="pageTaille">Nombre d'Ã©lÃ©ments par page.</param>

        /// <returns></returns>

        [HttpPost("liste-par-condition-par-page/{pageNumero}/{pageTaille}")]

        public async Task<ActionResult<ResultatPage<SocieteCore>>> ListeSocieteParConditionParPage([FromBody] CritereRecherche critereRecherche, [FromRoute] int pageNumero, [FromRoute] int pageTaille)

        {

            var resultat = await _societeCoreBusiness.ListeSocieteParConditionParPageAsync(critereRecherche, pageNumero, pageTaille);

            return Ok(resultat);

        }

    }

}

 
/*
    ============================================================
    INJECTION DE DÃ%PENDANCES â?" copier dans Program.cs
    ============================================================
 
    builder.Services.AddScoped<ISocieteCoreBusiness, SocieteCoreBusiness>();
    builder.Services.AddScoped<ISocieteCoreRepository, SocieteCoreRepository>();
 
*/
