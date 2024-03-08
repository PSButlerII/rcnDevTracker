using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NeutrinoApi;
using ReconDevTrack.Extentions;
using ReconDevTrack.Services;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ReconDevTrack.NeutrinoApi
{
    public  class BadWordFilter
    {
        private readonly NeutrinoApiClientSettings _neutrinoApiClientSettings;
        private ReconLogger logger = new ReconLogger();
        
        // Parameterless constructor
        public BadWordFilter() : this(GetDefaultNeutrinoApiSettings())
        {
        }

        // Constructor that takes IOptions<NeutrinoApiClientSettings>
        public BadWordFilter(IOptions<NeutrinoApiClientSettings> neutrinoApiClientSettings)
        {
            _neutrinoApiClientSettings = neutrinoApiClientSettings.Value;
            
        }

        // Static method to provide default NeutrinoApiSettings
        private static IOptions<NeutrinoApiClientSettings> GetDefaultNeutrinoApiSettings()
        {
            // Example of creating default settings, adjust according to your actual defaults
            var defaultSettings = new NeutrinoApiClientSettings
            {
                // Assign default values here
                UserId = "",
                ApiKey = ""
            };
            return Options.Create(defaultSettings);
        }
        /// <summary>Main</summary>
        public bool ExecRequest(string context)
        {
            var neutrinoApiClient = new NeutrinoApiClient(_neutrinoApiClientSettings.UserId, _neutrinoApiClientSettings.ApiKey);
            var parameters = new Dictionary<string, string>
            {                
                // The character to use to censor out the bad words found
                { "censor-character", "" },
                
                // Which catalog of bad words to use, we currently maintain two bad word catalogs:
                // • strict - the largest database of bad words which includes profanity, obscenity, sexual, rude,
                //   cuss, dirty, swear and objectionable words and phrases. This catalog is suitable for
                //   environments of all ages including educational or children's content
                // • obscene - like the strict catalog but does not include any mild profanities, idiomatic
                //   phrases or words which are considered formal terminology. This catalog is suitable for adult
                //   environments where certain types of bad words are considered OK
                { "catalog", "strict" },
                
                // The content to scan. This can be either a URL to load from, a file upload (multipart/form-data)
                // or an HTML content string
                { "content", context }
            };

            var response = neutrinoApiClient.BadWordFilter(parameters);
            if (response.IsOK())
            {
                var data = response.Data;

                // API request successful, print out the response data
                logger.Log("API Response OK: ");

                // An array of the bad words found
                logger.LogTrace("bad-words-list: {0}", data.TryGetProperty("bad-words-list", out var badWordsList) ? badWordsList.ToString() : "NULL");

                // Total number of bad words detected
                logger.LogTrace("bad-words-total: {0}", data.TryGetProperty("bad-words-total", out var badWordsTotal) ? badWordsTotal.ToString() : "NULL");

                // The censored content (only set if censor-character has been set)
                logger.LogTrace("censored-content: {0}", data.TryGetProperty("censored-content", out var censoredContent) ? censoredContent.ToString() : "NULL");

                // Does the text contain bad words
                logger.LogTrace("is-bad: {0}", data.TryGetProperty("is-bad", out var isBad) ? isBad.ToString() : "NULL");

                if (isBad.ToString() == "true")
                {
                    return false;
                }
                else
                {
                    return true;
                }
             
            }
            else
            {
                logger.LogError("API Error: {0}, Error Code: {1}, HTTP Status Code: {2}",
                    response.ErrorMessage,
                    response.ErrorCode.ToString(),
                    response.HttpStatusCode.ToString()); // you should handle this gracefully!
                logger.LogError($"{response.ErrorCause}");
                return false;
            }
        }
    }
}
