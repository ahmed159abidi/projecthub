using GestCom.Core.ApiParamArticle.Domain.Interfaces.Repository;

using GestCom.Core.ApiParamArticle.Domain.Interfaces.Business;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using GestCom.Core.ApiParamArticle.Domain.Models;



namespace GestCom.Core.ApiParamArticle.Application

{

    public class Article_Prix_AchatCoreBusiness : IArticle_Prix_AchatCoreBusiness

    {

        private readonly IArticle_Prix_AchatCoreRepository _article_Prix_AchatCoreRepository;



        public Article_Prix_AchatCoreBusiness(IArticle_Prix_AchatCoreRepository article_Prix_AchatCoreRepository)

        {

            _article_Prix_AchatCoreRepository = article_Prix_AchatCoreRepository;

        }



        public async Task<bool> AjouterArticle_Prix_AchatAsync(Article_Prix_AchatCore article_Prix_AchatCore)

            => await _article_Prix_AchatCoreRepository.AjouterArticle_Prix_AchatCoreAsync(article_Prix_AchatCore);



        public async Task<bool> ModifierArticle_Prix_AchatAsync(Article_Prix_AchatCore article_Prix_AchatCore)

            => await _article_Prix_AchatCoreRepository.ModifierArticle_Prix_AchatCoreAsync(article_Prix_AchatCore);



        public async Task<bool> SupprimerArticle_Prix_AchatAsync()

            => await _article_Prix_AchatCoreRepository.SupprimerArticle_Prix_AchatCoreAsync();



        public async Task<bool> SupprimerArticle_Prix_AchatParConditionAsync(CritereRecherche critereRecherche)

            => await _article_Prix_AchatCoreRepository.SupprimerArticle_Prix_AchatCoreParConditionAsync(critereRecherche);



        public async Task<Article_Prix_AchatCore> ObtenirArticle_Prix_AchatParAsync()

            => await _article_Prix_AchatCoreRepository.ObtenirArticle_Prix_AchatCoreParAsync();



        public async Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatAsync()

            => await _article_Prix_AchatCoreRepository.ListeArticle_Prix_AchatCoreAsync();



        public async Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParConditionAsync(CritereRecherche critereRecherche)

            => await _article_Prix_AchatCoreRepository.ListeArticle_Prix_AchatCoreParConditionAsync(critereRecherche);



        public async Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParPageAsync(int pageNumero, int pageTaille)

            => await _article_Prix_AchatCoreRepository.ListeArticle_Prix_AchatCoreParPageAsync(pageNumero, pageTaille);



        public async Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille)

            => await _article_Prix_AchatCoreRepository.ListeArticle_Prix_AchatCoreParConditionParPageAsync(critereRecherche, pageNumero, pageTaille);

    }

}

