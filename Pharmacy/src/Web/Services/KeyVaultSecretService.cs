using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PharmacyNetwork.Web.Services
{
    /// <summary>
    /// Service for retrieving secrets from Azure Key Vault
    /// </summary>
    public class KeyVaultSecretService : ISecretService
    {
        private readonly SecretClient _secretClient;
        private readonly ILogger<KeyVaultSecretService> _logger;

        public KeyVaultSecretService(IConfiguration configuration, ILogger<KeyVaultSecretService> logger)
        {
            _logger = logger;
            var keyVaultName = configuration["KeyVaultName"];

            if (string.IsNullOrEmpty(keyVaultName))
            {
                _logger.LogWarning("KeyVaultName is not configured. Secret retrieval will not be available.");
                _secretClient = null;
            }
            else
            {
                var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.net/");
                _secretClient = new SecretClient(keyVaultUri, new DefaultAzureCredential());
                _logger.LogInformation($"KeyVaultSecretService initialized with vault: {keyVaultName}");
            }
        }

        /// <summary>
        /// Get a secret value from Azure Key Vault
        /// </summary>
        /// <param name="secretName">The name of the secret</param>
        /// <returns>The secret value</returns>
        public async Task<string> GetSecretAsync(string secretName)
        {
            if (_secretClient == null)
            {
                _logger.LogWarning($"Cannot retrieve secret '{secretName}' - KeyVault is not configured.");
                return null;
            }

            try
            {
                var secret = await _secretClient.GetSecretAsync(secretName);
                _logger.LogInformation($"Successfully retrieved secret: {secretName}");
                return secret.Value.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to retrieve secret '{secretName}' from Key Vault.");
                throw;
            }
        }
    }
}
