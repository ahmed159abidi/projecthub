using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;



namespace GestCom.Core.ApiParamArticle.Domain.Interfaces.Business

{

    public interface IArticle_Prix_AchatCoreBusiness

    {

        Task<bool> AjouterArticle_Prix_AchatAsync(Article_Prix_AchatCore article_Prix_AchatCore);

        Task<bool> ModifierArticle_Prix_AchatAsync(Article_Prix_AchatCore article_Prix_AchatCore);

        Task<bool> SupprimerArticle_Prix_AchatAsync();

        Task<bool> SupprimerArticle_Prix_AchatParConditionAsync(CritereRecherche critereRecherche);

        Task<Article_Prix_AchatCore> ObtenirArticle_Prix_AchatParAsync();

        Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatAsync();

        Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParConditionAsync(CritereRecherche critereRecherche);

        Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParPageAsync(int pageNumero, int pageTaille);

        Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille);

    }

}

