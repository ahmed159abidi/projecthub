using GestCom.Core.ApiParamArticle.Domain.Models;



namespace GestCom.Core.ApiParamArticle.Infrastructure

{

    public static class SocieteCoreMapper

    {

        public static object GetParameters(SocieteCore societeCore)

        {

            return new

            {

                societeCore.id,

                societeCore.nom,

                societeCore.address,

                societeCore.planAbonnement,

                societeCore.actif,

            };

        }

    }

}

