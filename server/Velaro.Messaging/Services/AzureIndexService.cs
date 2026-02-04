using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Microsoft.Extensions.Configuration;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Extensions;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public interface IAzureIndexService
{
    Task<AzureIndexes> GetIndex(int siteId, int indexId);
    Task<AzureIndexes> GetIndexByName(int siteId, string indexName);
    Task<SearchIndex> CreateAzureIndexAsync(string indexName, bool semanticConfigEnabled);
    Task<SearchIndexer> CreateAzureIndexerAsync(string indexName, int siteId);
    
    Task<string> DeleteAzureIndexAsync(AzureIndexes indexes);
    Task<string> QueryIndexAsync(string query, AzureIndexes index);
    
}
    public class AzureIndexService(MessagingContext context, BlobStorageService blobStorageService) : IAzureIndexService
    {
        private readonly ILoggingService _logger = new LoggingService<AzureIndexService>();

        public async Task<AzureIndexes> GetIndex(int siteId, int indexId)
        {
            var index = await context.AzureIndexes
                .Where(x => x.Id == indexId)
                .Where(x => x.SiteId == siteId)
                .FirstOrDefaultAsync();
            return index;
        }
        
        public async Task<AzureIndexes> GetIndexByName(int siteId, string indexName)
        {
            var index = await context.AzureIndexes
                .Where(x => x.Name == indexName)
                .Where(x => x.SiteId == siteId)
                .FirstOrDefaultAsync();
            return index;
        }
        
        public async Task<SearchIndex> CreateAzureIndexAsync(string indexName, bool semanticConfigEnabled)
        {
            // Create Search Index Client
            var indexClient = GetSearchIndexClient();
            
            // Create FieldBuilder for Generic Vector Data Scheme
            FieldBuilder fieldBuilder = new FieldBuilder();
            var searchFields = fieldBuilder.Build(typeof(VectorData));
            
            // Add Vector Search Profile, Search Algorithm, and Vectorizer
            var vectorSearch = new VectorSearch
            {
                Profiles =
                {
                    new VectorSearchProfile("vector-profile", "vector-config")
                    {
                        VectorizerName = "velaro-vectorizer",
                    }
                },
                Algorithms =
                {
                    new HnswAlgorithmConfiguration("vector-config")
                    {
                        Parameters = new HnswParameters
                        {
                            M = 4,  // Number of bi-directional links per node
                            EfConstruction = 400, // Size of the dynamic list for candidate nodes during indexing
                            EfSearch = 500, // Size of the dynamic list for candidate nodes during search
                            Metric = VectorSearchAlgorithmMetric.Cosine // Distance metric (e.g., Cosine, Euclidean, DotProduct)
                        }
                    }
                },
                Vectorizers =
                {
                    new AzureOpenAIVectorizer("velaro-vectorizer")
                    {
                        Parameters = new AzureOpenAIVectorizerParameters()
                        {
                            ResourceUri = new Uri(AppSettings.AzureOpenAiEndpoint),
                            ApiKey = AppSettings.OpenAiApiKey,
                            DeploymentName= "text-embedding-ada-002-test",
                            ModelName = "text-embedding-ada-002"
                        }
                    }
                }
            };
            
            // Build Search Index Object
            var searchIndex = new SearchIndex(indexName)
            {
                Fields = searchFields,
                VectorSearch = vectorSearch
            };
            
            // Create the semantic configuration if needed
            if (semanticConfigEnabled)
            {
                searchIndex.SemanticSearch = new SemanticSearch();
                var semanticConfig = new SemanticConfiguration(
                    name: indexName + "-semantic-configuration",
                    prioritizedFields: new SemanticPrioritizedFields()
                    {
                        TitleField = new SemanticField("chunk"),
                        ContentFields =
                        {
                            new SemanticField("chunk")
                        },
                        KeywordsFields =
                        {
                            new SemanticField("chunk")
                        }
                    }
                );
                searchIndex.SemanticSearch.Configurations.Add(semanticConfig);
            }
            
            // Create Index in Azure
            var response = await indexClient.CreateOrUpdateIndexAsync(searchIndex);
            return response;
        }

        public async Task<SearchIndexer> CreateAzureIndexerAsync(string indexName, int siteId)
        {
            // Create Indexer Client
            var searchClient = GetSearchIndexerClient();
            
            // Determine location of Training Files
            // Each index has its own folder: {siteId}/ai-upload/{indexName}/
            var query = $"{siteId}/ai-upload/{indexName}/";
            var connectionString = AppSettings.FileStorageConnectionString;
            if (AppSettings.FileStorageConnectionString == "UseDevelopmentStorage=true")
            {
                query = $"{Environment.MachineName}/{siteId}/ai-upload/{indexName}/";
                connectionString = AppSettings.AiDataSourceConnectionString;
            }
            
            // Create Data Source Connection
            var dataSource = new SearchIndexerDataSourceConnection(
                name: indexName + "-datasource",
                type: SearchIndexerDataSourceType.AzureBlob, 
                connectionString: connectionString,
                container: new SearchIndexerDataContainer("ai-training")
                {
                    Query = query
                }
            );
            await searchClient.CreateOrUpdateDataSourceConnectionAsync(dataSource);
            
            // Create Projection Selector Parameters
            var projectionSelector = new SearchIndexerIndexProjectionSelector(
                targetIndexName: indexName,
                parentKeyFieldName: "parent_id",
                sourceContext: "/document/pages/*",
                mappings: new List<InputFieldMappingEntry>
                {
                    new("text_vector")
                    {
                        Source = "/document/pages/*/text_vector"
                    },
                    new("chunk")
                    {
                        Source = "/document/pages/*"
                    },
                    new("title")
                    {
                        Source = "/document/title"
                    }
                }
            );
            
            // Create index projection
            var indexProjection = new SearchIndexerIndexProjection(
                selectors: new List<SearchIndexerIndexProjectionSelector>
                {
                    projectionSelector
                }
            )
            {
                Parameters = new SearchIndexerIndexProjectionsParameters()
                {
                    ProjectionMode = IndexProjectionMode.SkipIndexingParentDocuments
                }
            };
            
            // Create the skillset
            var skills = new List<SearchIndexerSkill>
            {
                new SplitSkill(new List<InputFieldMappingEntry>
                {
                    new("text") { Source = "/document/content" }
                },
                new List<OutputFieldMappingEntry>
                {
                    new("textItems") { TargetName = "pages" }
                })
                {
                    Name = "#1",
                    Description = "Split skill to chunk documents",
                    Context = "/document",
                    DefaultLanguageCode = "en",
                    TextSplitMode = TextSplitMode.Pages,
                    MaximumPageLength = 2000,
                    PageOverlapLength = 500,
                    MaximumPagesToTake = 0
                },
                new AzureOpenAIEmbeddingSkill(new List<InputFieldMappingEntry>
                {
                    new("text") { Source = "/document/pages/*" }
                },new List<OutputFieldMappingEntry>
                {
                    new("embedding") { TargetName = "text_vector" }
                } )
                {
                    Name = "#2",
                    Context = "/document/pages/*",
                    ResourceUri = new Uri(AppSettings.AzureOpenAiEndpoint),
                    ApiKey = AppSettings.OpenAiApiKey,
                    DeploymentName = "text-embedding-ada-002-test",
                    ModelName = "text-embedding-ada-002"
                }
            };
            var skillSet = new SearchIndexerSkillset(indexName + "-skillset", skills)
            {
                IndexProjection = indexProjection
            };
            await searchClient.CreateOrUpdateSkillsetAsync(skillSet);
            
            // Create Indexer
            var indexer = new SearchIndexer(
                name: indexName + "-indexer",
                dataSourceName: dataSource.Name,
                targetIndexName: indexName
            )
            {
                SkillsetName = indexName + "-skillset",
                Parameters = new IndexingParameters()
            };
            indexer.FieldMappings.Add(new FieldMapping("metadata_storage_name")
            {
                TargetFieldName = "title"
            });
            indexer.Parameters.Configuration["dataToExtract"] = BlobIndexerDataToExtract.ContentAndMetadata;
            indexer.Parameters.Configuration["parsingMode"] = BlobIndexerParsingMode.Default;
            
            await searchClient.CreateOrUpdateIndexerAsync(indexer);
            return indexer;
        }

        public async Task<string> DeleteAzureIndexAsync(AzureIndexes index)
        {
            SearchIndexClient searchClient = GetSearchIndexClient();
            SearchIndexerClient searchIndexerClient = GetSearchIndexerClient();
            try
            {
                // Delete the Data Source
                await searchIndexerClient.DeleteDataSourceConnectionAsync(index.Name.ToLower() + "-datasource");
                Console.WriteLine($"Data source '{index.Name + "'s datasource"}' deleted successfully.");
                
                // Delete the Skillset
                await searchIndexerClient.DeleteSkillsetAsync(index.Name.ToLower() + "-skillset");
                Console.WriteLine($"Skillset '{index.Name + "'s skillset"}' deleted successfully.");
                
                // Delete the Indexer
                await searchIndexerClient.DeleteIndexerAsync(index.Name.ToLower() + "-indexer");
                Console.WriteLine($"Indexer '{index.Name + "'s indexer"}' deleted successfully.");
                
                // Delete the Index
                await searchClient.DeleteIndexAsync(index.Name.ToLower());
                Console.WriteLine($"Index '{index.Name}' deleted successfully.");
                
                return $"'{index.Name}' and it's dependencies deleted successfully.";
            }
            catch (Exception e)
            {
                _logger.Exception(e);
                return $"'{index.Name}' delete failed";
            }
        }

        public async Task<string> QueryIndexAsync(string query, AzureIndexes index)
        { 
            string searchResults = "";
            try
            {
                if (query != null)
                {
                    // Determine if SemanticSearch is Enabled and Configure Search Options accordingly
                    if (index.SemanticSearchEnabled == false){
                        SearchClient searchClient = GetSearchClient(index);
                        SearchOptions options = new SearchOptions()
                        {
                            QueryLanguage = QueryLanguage.EnUs,
                            VectorSearch = new()
                            {
                                Queries =
                                {
                                    new VectorizableTextQuery(query) {
                                        KNearestNeighborsCount = index.SearchSize,
                                        Fields = { "text_vector" }
                                    } 
                                }
                            }
                        };
                        
                        // Query the Index
                        SearchResults<VectorData> results =
                           await searchClient.SearchAsync<VectorData>(options);
                        
                        // Compile results
                        foreach (SearchResult<VectorData> result in results.GetResults())
                        {
                            var resultData = result.Document.chunk;
                            searchResults += resultData + Environment.NewLine;
                        }
                    }
                    
                    // Used if SemanticSearch is Enabled
                    else
                    {
                        SearchClient searchClient = GetSearchClient(index);
                        SearchOptions options = new SearchOptions()
                        {
                            Size = index.SearchSize,
                            SemanticSearch = new()
                            {
                                SemanticConfigurationName = index.Name + "-semantic-configuration",
                                QueryCaption = new(QueryCaptionType.Extractive)
                            },
                            QueryLanguage = QueryLanguage.EnUs,
                            QueryType = SearchQueryType.Semantic
                        };
                        SearchResults<Value> results =
                            await searchClient.SearchAsync<Value>(query, options);
                        foreach (SearchResult<Value> result in results.GetResults())
                        {
                            var semanticResult = result.SemanticSearch;
                            var highlights = semanticResult.Captions[0].Highlights;
                            if (!highlights.IsNullOrEmpty())
                            {
                                searchResults += highlights;
                            }
                            else
                            {
                                searchResults += semanticResult.Captions[0].Text;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.Exception(e);
                return "there was a problem returning the result of the search";
            }
            return searchResults;
        }
        
        private static SearchIndexClient GetSearchIndexClient()
        {
            SearchIndexClient indexClient = new SearchIndexClient(
                new Uri(AppSettings.AzureSearchEndpoint),
                new AzureKeyCredential(AppSettings.AzureSearchKey)
            );
            return indexClient;
        }
        
        private static SearchIndexerClient GetSearchIndexerClient()
        {
            SearchIndexerClient indexClient = new SearchIndexerClient(
                new Uri(AppSettings.AzureSearchEndpoint),
                new AzureKeyCredential(AppSettings.AzureSearchKey)
            );
            return indexClient;
        }
        
        private SearchClient GetSearchClient(AzureIndexes index)
        {
            var indexClient = GetSearchIndexClient();
            SearchClient searchClient = indexClient.GetSearchClient(index.Name.ToLower());
            return searchClient;
        } 
        
        public class VectorData
        {
            [SearchableField(IsKey = true, IsSortable = true, AnalyzerName = "keyword")]
            public string chunk_id { get; set; }
            [SimpleField(IsFilterable = true)]
            public string parent_id { get; set; }
            [SearchableField]
            public string chunk { get; set; }
            [SearchableField]
            public string title { get; set; }
            [VectorSearchField(VectorSearchDimensions = 1536, VectorSearchProfileName = "vector-profile")]
            public List<float> text_vector { get; set; }
        }

        public class Value
        {
            [JsonProperty("@search.score")]
            public double searchscore { get; set; }
            
            [JsonProperty("@search.rerankerScore")]
            public double searchrerankerScore { get; set; }
            
            [JsonProperty("@search.captions")]
            public List<SearchCaption> searchcaptions { get; set; }
            public string chunk_id { get; set; }
            public string parent_id { get; set; }
            public string chunk { get; set; }
            public string title { get; set; }
        }
        public class SearchCaption
        {
            [JsonProperty("text")]
            public string text { get; set; }
            [JsonProperty("highlights")]
            public string highlights { get; set; }
        }
        
    }