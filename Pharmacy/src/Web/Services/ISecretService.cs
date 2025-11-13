using System.Threading.Tasks;

namespace PharmacyNetwork.Web.Services
{
    /// <summary>
    /// Interface for retrieving secrets from Azure Key Vault
    /// </summary>
    public interface ISecretService
    {
        /// <summary>
        /// Get a secret value from Azure Key Vault
        /// </summary>
        /// <param name="secretName">The name of the secret</param>
        /// <returns>The secret value</returns>
        Task<string> GetSecretAsync(string secretName);
    }
}
