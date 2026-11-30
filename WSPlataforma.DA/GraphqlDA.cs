using GraphQL;

using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class GraphqlDA : ConnectionBase
    {
        public int cantidadMeses(int? codRenov, int nbranch = 0)
        {
            var meses = 0;
            string[][] arr;

            if (nbranch == 71)
            {
                arr = ELog.obtainConfig("cantidadMesesVCF").Split(';').Select(x => x.Split(',')).ToArray();
            }
            else
            {
                arr = ELog.obtainConfig("cantidadMeses").Split(';').Select(x => x.Split(',')).ToArray();
            }

            foreach (var item in arr)
            {
                if (item[0] == codRenov.ToString())
                {
                    meses = Convert.ToInt32(item[1]);
                }

            }

            return meses;
        }

        public async Task<ResponseGraph> getSegmentGraph(string segmentId, string nbranch)
        {
            var response = new ResponseGraph() { codError = 0 };

            var segment = new SegmentGraph()
            {
                id = segmentId
            };

            try
            {
                // Se setea la url del servicio
                var URI_SendNotification = ELog.obtainConfig("urlGraphqlTarifario" + nbranch);

                // Se crea objeto Graphql
                var query = new GraphQLRequest
                {
                    Query = @"query ObtenerSegmentoPD($id: ID!) {
                              entity(type: ""Segment"", id: $id) {
                                ...FullSegment
                                            }
                            }

                            fragment FullSegment on Segment {
                                        _id
                                modules {
                                    ...FullModule
                                }
                                rules {
                                    ...FullRule
                                }
                            }

                            fragment FullCoverage on Coverage {
                                id
                                code
                                status
                                description
                                limit
                                hours
                                required
                                capitalCovered
                                capital {
                                    min
                                    max
                                    base
                                }
                                stayAge {
                                    min
                                    max
                                    base
                                }
                                entryAge {
                                    min
                                    max
                                  base
                                }
                            }

                            fragment FullBenefit on Benefit {
                                id
                                code
                                description
                                coverages {
                                    id
                                    code
                                    description
                                }
                            }

                            fragment FullAssistance on Assistance {
                                id
                                code
                                description
                                provider {
                                    code
                                    description
                                }
                                document
                            }

                            fragment FullModule on SegmentModule {
                                id
                                description
                                benefits {
                                    ...FullBenefit
                                }
                                coverages {
                                    ...FullCoverage
                                }
                                assistances {
                                    ...FullAssistance
                                }
                            }

                            fragment FullRule on Rule {
                                id
                                status
                                definition {
                                    _id
                                    code
                                    order
                                    type
                                    description
                                }
                                ... on ConditionalValueRule {
                                    condition
                                    value
                                }
                                ... on NumericRangeRule {
                                    range {
                                        min
                                        max
                                        type
                                    }
                                }
                                ... on ConditionalMultipleValueRule {
                                    condition
                                    values
                                }
                                ... on LogicRule {
                                    active
                                }
                                ... on MultipleSelectionRule {
                                    values
                                    inclusion
                                }
                        } ",
                    Variables = new { id = segmentId }
                };

                // Objeto Graphql se pasa a json 
                var request = JsonHelper.Serialize(query);

                // Se invoca a servicio Graphql
                var json = await new WebServiceUtil().invocarServicioGraphql(request, URI_SendNotification, "Tarifario", nbranch);
                response = JsonHelper.Deserialize<ResponseGraph>(json);

                if (response.data == null || (response.data.entity == null && response.errors == null))
                {
                    response.codError = 1;
                    response.message = "Hubo un error al consultar el servicio.";
                }
                else
                {
                    if (response.errors != null)
                    {
                        response.codError = 1;

                        foreach (var item in response.errors)
                        {
                            response.message = response.message + " " + item.message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.codError = 1;
                response.message = ex.ToString();
                LogControl.save("getSegmentGraph", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

        public async Task<ResponseGraph> GetDepartamentos()
        {
            var response = new ResponseGraph() { codError = 0 };

            try
            {
                // Se setea la url del servicio
                var URI_SendNotification = ELog.obtainConfig("urlGraphqlCore");

                // Se crea objeto Graphql
                var queryNotification = new GraphQLRequest
                {
                    Query = @"{
                                departments {
                                    items {
                                        id
                                        description
                                    }
                                }
                            }",
                };

                // Objeto Graphql se pasa a json 
                var request = JsonHelper.Serialize(queryNotification);

                // Se invoca a servicio Graphql
                var json = await new WebServiceUtil().invocarServicioGraphql(request, URI_SendNotification, "Core");
                response = JsonHelper.Deserialize<ResponseGraph>(json);

                if (response.data == null || (response.data.departments == null && response.errors == null))
                {
                    response.codError = 1;
                    response.message = "Hubo un error al consultar el servicio.";
                }
                else
                {
                    if (response.errors != null)
                    {
                        response.codError = 1;

                        foreach (var item in response.errors)
                        {
                            response.message = response.message + " " + item.message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.codError = 1;
                response.message = ex.ToString();
                LogControl.save("GetDepartamentos", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }
    }

}
