using GestCom.Core.ApiParamArticle.Domain.Interfaces.Repository;

using GestCom.Core.ApiParamArticle.Domain.Models;

using GestCom.Core.ApiParamArticle.Domain.Models.Commun;

using GestCom.Core.ApiParamArticle.Infrastructure.Dapper;

using Dapper;

using System.Data;



namespace GestCom.Core.ApiParamArticle.Infrastructure

{

    public class SocieteCoreRepository : ISocieteCoreRepository

    {

        private readonly DapperContext _context;



        public SocieteCoreRepository(DapperContext context)

        {

            _context = context;

        }



        public async Task<bool> AjouterSocieteCoreAsync(SocieteCore societeCore)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Societe_i, SocieteCoreMapper.GetParameters(societeCore), commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me d'ajout : {ex.Message}");

            }

        }



        public async Task<bool> ModifierSocieteCoreAsync(SocieteCore societeCore)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Societe_u, SocieteCoreMapper.GetParameters(societeCore), commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de modification : {ex.Message}");

            }

        }



        public async Task<bool> SupprimerSocieteCoreAsync(string id)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Societe_d, new { id }, commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de suppression : {ex.Message}");

            }

        }



        public async Task<bool> SupprimerSocieteCoreParConditionAsync(CritereRecherche critereRecherche)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    var response = await connection.QueryFirstOrDefaultAsync<int>

                        (Constants.Ps_Societe_d_ParCondition, new { CritereRecherche = condition }, commandType: CommandType.StoredProcedure);

                    return response > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de suppression par condition : {ex.Message}");

            }

        }



        public async Task<SocieteCore> ObtenirSocieteCoreParidAsync(string id)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    return await connection.QueryFirstOrDefaultAsync<SocieteCore>

                        (Constants.Ps_Societe_s_Parid, new { id }, commandType: CommandType.StoredProcedure);

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration : {ex.Message}");

            }

        }



        public async Task<List<SocieteCore>> ListeSocieteCoreAsync()

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    var result = await connection.QueryAsync<SocieteCore>

                        (Constants.Ps_Societe_s_Liste, commandType: CommandType.StoredProcedure);

                    return result.AsList();

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration de la liste : {ex.Message}");

            }

        }



        public async Task<List<SocieteCore>> ListeSocieteCoreParConditionAsync(CritereRecherche critereRecherche)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    var result = await connection.QueryAsync<SocieteCore>

                        (Constants.Ps_Societe_s_Liste_ParCondition, new { condition }, commandType: CommandType.StoredProcedure);

                    return result.AsList();

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration de la liste par condition : {ex.Message}");

            }

        }



        public async Task<ResultatPage<SocieteCore>> ListeSocieteCoreParPageAsync(int pageNumero, int pageTaille)

        {

            try

            {

                using (var connection = _context.CreateConnection())

                {

                    using var multi = await connection.QueryMultipleAsync(

                        Constants.Ps_Societe_s_Liste_Page,

                        new { PageNumero = pageNumero, PageTaille = pageTaille },

                        commandType: CommandType.StoredProcedure);

                    var data       = (await multi.ReadAsync<SocieteCore>()).AsList();

                    var totalCount = await multi.ReadFirstOrDefaultAsync<int>();

                    return new ResultatPage<SocieteCore> { Items = data, TotalCount = totalCount, PageNumber = pageNumero, PageSize = pageTaille };

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration paginÃ©e : {ex.Message}");

            }

        }



        public async Task<ResultatPage<SocieteCore>> ListeSocieteCoreParConditionParPageAsync(CritereRecherche critereRecherche, int pageNumero, int pageTaille)

        {

            try

            {

                string condition = SoftProExtensions.ToSqlCondition(critereRecherche);

                using (var connection = _context.CreateConnection())

                {

                    using var multi = await connection.QueryMultipleAsync(

                        Constants.Ps_Societe_s_Liste_ParCondition_Page,

                        new { Condition = condition, PageNumero = pageNumero, PageTaille = pageTaille },

                        commandType: CommandType.StoredProcedure);

                    var data       = (await multi.ReadAsync<SocieteCore>()).AsList();

                    var totalCount = await multi.ReadFirstOrDefaultAsync<int>();

                    return new ResultatPage<SocieteCore> { Items = data, TotalCount = totalCount, PageNumber = pageNumero, PageSize = pageTaille };

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"ProblÃ¨me de rÃ©cupÃ©ration paginÃ©e par condition : {ex.Message}");

            }

        }

    }

}

