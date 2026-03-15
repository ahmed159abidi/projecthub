using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;



namespace GestCom.Core.ApiParamArticle.Domain.Interfaces.Business

{

    public interface ISocieteCoreBusiness

    {

        Task<bool> AjouterSocieteAsync(SocieteCore societeCore);

        Task<bool> ModifierSocieteAsync(SocieteCore societeCore);

        Task<bool> SupprimerSocieteAsync(string id);

        Task<bool> SupprimerSocieteParConditionAsync(CritereRecherche critereRecherche);

        Task<SocieteCore> ObtenirSocieteParidAsync(string id);

        Task<List<SocieteCore>> ListeSocieteAsync();

        Task<List<SocieteCore>> ListeSocieteParConditionAsync(CritereRecherche critereRecherche);

        Task<ResultatPage<SocieteCore>> ListeSocieteParPageAsync(int pageNumero, int pageTaille);

        Task<ResultatPage<SocieteCore>> ListeSocieteParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille);

    }

}

