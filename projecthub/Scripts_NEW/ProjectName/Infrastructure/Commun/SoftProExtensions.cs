using CliniPro.Core.ApiMajFinance.Domain.Models.Commun;

namespace CliniPro.Core.ApiMajFinance.Infrastructure.Commun
{
    public static class SoftProExtensions
    {
        /// <summary>
        /// Génère une condition SQL à partir d'un sensemble de critères de recherche
        /// </summary>
        internal static string ToSqlCondition(CritereRecherche critereRecherche)
        {
            string condition = "";
            foreach (var critere in critereRecherche.Criteres)
            {
                if (condition != "")
                    condition = $"{condition} AND ";
                else condition = $"{condition} ";
                condition = $"{condition} {critere.Key} = '{critere.Value}'";
            }
            return condition;
        }
    }
}
