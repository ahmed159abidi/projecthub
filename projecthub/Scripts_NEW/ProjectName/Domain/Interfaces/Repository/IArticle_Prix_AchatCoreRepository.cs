using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;



namespace GestCom.Core.ApiParamArticle.Domain.Interfaces.Repository

{

    public interface IArticle_Prix_AchatCoreRepository

    {

        Task<bool> AjouterArticle_Prix_AchatCoreAsync(Article_Prix_AchatCore article_Prix_AchatCore);

        Task<bool> ModifierArticle_Prix_AchatCoreAsync(Article_Prix_AchatCore article_Prix_AchatCore);

        Task<bool> SupprimerArticle_Prix_AchatCoreAsync();

        Task<bool> SupprimerArticle_Prix_AchatCoreParConditionAsync(CritereRecherche critereRecherche);

        Task<Article_Prix_AchatCore> ObtenirArticle_Prix_AchatCoreParAsync();

        Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreAsync();

        Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParConditionAsync(CritereRecherche critereRecherche);

        Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParPageAsync(int pageNumero, int pageTaille);

        Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille);

    }

}

