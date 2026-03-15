using GestCom.Core.ApiParamArticle.Domain.Interfaces.Repository;

using GestCom.Core.ApiParamArticle.Domain.Interfaces.Business;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using GestCom.Core.ApiParamArticle.Domain.Models;



namespace GestCom.Core.ApiParamArticle.Application

{

    public class SocieteCoreBusiness : ISocieteCoreBusiness

    {

        private readonly ISocieteCoreRepository _societeCoreRepository;



        public SocieteCoreBusiness(ISocieteCoreRepository societeCoreRepository)

        {

            _societeCoreRepository = societeCoreRepository;

        }



        public async Task<bool> AjouterSocieteAsync(SocieteCore societeCore)

            => await _societeCoreRepository.AjouterSocieteCoreAsync(societeCore);



        public async Task<bool> ModifierSocieteAsync(SocieteCore societeCore)

            => await _societeCoreRepository.ModifierSocieteCoreAsync(societeCore);



        public async Task<bool> SupprimerSocieteAsync(string id)

            => await _societeCoreRepository.SupprimerSocieteCoreAsync(id);



        public async Task<bool> SupprimerSocieteParConditionAsync(CritereRecherche critereRecherche)

            => await _societeCoreRepository.SupprimerSocieteCoreParConditionAsync(critereRecherche);



        public async Task<SocieteCore> ObtenirSocieteParidAsync(string id)

            => await _societeCoreRepository.ObtenirSocieteCoreParidAsync(id);



        public async Task<List<SocieteCore>> ListeSocieteAsync()

            => await _societeCoreRepository.ListeSocieteCoreAsync();



        public async Task<List<SocieteCore>> ListeSocieteParConditionAsync(CritereRecherche critereRecherche)

            => await _societeCoreRepository.ListeSocieteCoreParConditionAsync(critereRecherche);



        public async Task<ResultatPage<SocieteCore>> ListeSocieteParPageAsync(int pageNumero, int pageTaille)

            => await _societeCoreRepository.ListeSocieteCoreParPageAsync(pageNumero, pageTaille);



        public async Task<ResultatPage<SocieteCore>> ListeSocieteParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille)

            => await _societeCoreRepository.ListeSocieteCoreParConditionParPageAsync(critereRecherche, pageNumero, pageTaille);

    }

}

