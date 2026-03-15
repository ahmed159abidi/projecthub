using GestCom.Core.ApiParamArticle.Domain.Interfaces.Repository;

using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using GestCom.Core.ApiParamArticle.Infrastructure.Dapper;

using Dapper;

using System.Data;



namespace GestCom.Core.ApiParamArticle.Infrastructure

{

    public class Article_Prix_AchatCoreRepository : IArticle_Prix_AchatCoreRepository

    {

        private readonly DapperContext _context;



        public Article_Prix_AchatCoreRepository(DapperContext context)

        {

            _context = context;

        }



        public async Task<bool> AjouterArticle_Prix_AchatCoreAsync(Article_Prix_AchatCore article_Prix_AchatCore)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Article_Prix_Achat_i, Article_Prix_AchatCoreMapper.GetParameters(article_Prix_AchatCore), commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me d'ajout : {ex.Message}");

            }

        }



        public async Task<bool> ModifierArticle_Prix_AchatCoreAsync(Article_Prix_AchatCore article_Prix_AchatCore)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Article_Prix_Achat_u, Article_Prix_AchatCoreMapper.GetParameters(article_Prix_AchatCore), commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de modification : {ex.Message}");

            }

        }



        public async Task<bool> SupprimerArticle_Prix_AchatCoreAsync()

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Article_Prix_Achat_d, new {  }, commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de suppression : {ex.Message}");

            }

        }



        public async Task<bool> SupprimerArticle_Prix_AchatCoreParConditionAsync(CritereRecherche critereRecherche)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Article_Prix_Achat_d_ParCondition, new { CritereRecherche = condition }, commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de suppression par condition : {ex.Message}");

            }

        }



        public async Task<Article_Prix_AchatCore> ObtenirArticle_Prix_AchatCoreParAsync()

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    return await connection.QueryFirstOrDefaultAsync<Article_Prix_AchatCore>

                        (Constants.Ps_Article_Prix_Achat_s_Par, new {  }, commandType: CommandType.StoredProcedure);

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration : {ex.Message}");

            }

        }



        public async Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreAsync()

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var result = await connection.QueryAsync<Article_Prix_AchatCore>

                        (Constants.Ps_Article_Prix_Achat_s_Liste, commandType: CommandType.StoredProcedure);

                    return result.AsList();

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration de la liste : {ex.Message}");

            }

        }



        public async Task<List<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParConditionAsync(CritereRecherche critereRecherche)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    var result = await connection.QueryAsync<Article_Prix_AchatCore>

                        (Constants.Ps_Article_Prix_Achat_s_Liste_ParCondition, new { condition }, commandType: CommandType.StoredProcedure);

                    return result.AsList();

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration de la liste par condition : {ex.Message}");

            }

        }



        public async Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParPageAsync(int pageNumero, int pageTaille)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    using var multi = await connection.QueryMultipleAsync(

                        Constants.Ps_Article_Prix_Achat_s_Liste_Page,

                        new { PageNumero = pageNumero, PageTaille = pageTaille },

                        commandType: CommandType.StoredProcedure);

                    var data       = (await multi.ReadAsync<Article_Prix_AchatCore>()).AsList();

                    var totalCount = await multi.ReadFirstOrDefaultAsync<int>();

                    return new ResultatPage<Article_Prix_AchatCore> { Items = data, TotalCount = totalCount, PageNumber = pageNumero, PageSize = pageTaille };

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration paginÃ©e : {ex.Message}");

            }

        }



        public async Task<ResultatPage<Article_Prix_AchatCore>> ListeArticle_Prix_AchatCoreParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    using var multi = await connection.QueryMultipleAsync(

                        Constants.Ps_Article_Prix_Achat_s_Liste_ParCondition_Page,

                        new { Condition = condition, PageNumero = pageNumero, PageTaille = pageTaille },

                        commandType: CommandType.StoredProcedure);

                    var data       = (await multi.ReadAsync<Article_Prix_AchatCore>()).AsList();

                    var totalCount = await multi.ReadFirstOrDefaultAsync<int>();

                    return new ResultatPage<Article_Prix_AchatCore> { Items = data, TotalCount = totalCount, PageNumber = pageNumero, PageSize = pageTaille };

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration paginÃ©e par condition : {ex.Message}");

            }

        }

    }

}

