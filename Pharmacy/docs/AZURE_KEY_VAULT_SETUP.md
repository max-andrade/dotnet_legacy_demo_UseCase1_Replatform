# Azure Key Vault Configuration Guide

This application has been migrated to use Azure Key Vault for secure credential management.

## Prerequisites

1. An Azure subscription
2. Azure CLI installed and configured
3. Azure Key Vault created in your subscription

## Configuration Steps

### 1. Create an Azure Key Vault (if not already created)

```bash
az keyvault create --name <your-keyvault-name> --resource-group <your-resource-group> --location <location>
```

### 2. Add Secrets to Key Vault

Add the required secrets to your Key Vault:

```bash
# Add database connection strings
az keyvault secret set --vault-name <your-keyvault-name> --name "ConnectionStrings--IdentityConnection" --value "Server=<server>;Database=PharmacyNetwork.Identity;User Id=<user>;Password=<password>;Encrypt=False;TrustServerCertificate=True;"

az keyvault secret set --vault-name <your-keyvault-name> --name "ConnectionStrings--PharmacyNetworkConnection" --value "Server=<server>;Database=PharmacyNetwork;User Id=<user>;Password=<password>;Encrypt=False;TrustServerCertificate=True;"

# Add default password for demo users
az keyvault secret set --vault-name <your-keyvault-name> --name "DefaultPassword" --value "<your-secure-password>"
```

**Note:** Azure Key Vault uses `--` (double dash) as a separator for hierarchical configuration keys. This maps to `:` in .NET configuration.

### 3. Configure Application Settings

Update `appsettings.json` or `appsettings.Production.json`:

```json
{
  "KeyVaultName": "<your-keyvault-name>"
}
```

### 4. Authentication Options

The application uses `DefaultAzureCredential` which supports multiple authentication methods:

#### Option A: Local Development with Azure CLI
```bash
az login
```

#### Option B: Local Development with Visual Studio
Sign in to Visual Studio with your Azure account.

#### Option C: Production with Managed Identity
Enable Managed Identity for your Azure App Service or Azure VM:

```bash
az webapp identity assign --name <app-name> --resource-group <resource-group>
```

Grant the managed identity access to Key Vault:

```bash
az keyvault set-policy --name <keyvault-name> --object-id <managed-identity-object-id> --secret-permissions get list
```

### 5. Running the Application

#### Local Development
Ensure you're authenticated with Azure CLI or Visual Studio, then run:

```bash
dotnet run --project src/Web/Web.csproj
```

#### Production Deployment
Deploy to Azure App Service with Managed Identity enabled. The application will automatically authenticate using the managed identity.

## Secret Name Mapping

The following secrets should be configured in Key Vault:

| Key Vault Secret Name | Configuration Key | Description |
|----------------------|-------------------|-------------|
| `ConnectionStrings--IdentityConnection` | `ConnectionStrings:IdentityConnection` | Identity database connection string |
| `ConnectionStrings--PharmacyNetworkConnection` | `ConnectionStrings:PharmacyNetworkConnection` | Main database connection string |
| `DefaultPassword` | `DefaultPassword` | Default password for demo user accounts |

## Fallback Behavior

If `KeyVaultName` is not configured or is empty, the application will:
- Use connection strings from `appsettings.json`
- Use the hardcoded `DEFAULT_PASSWORD` constant from `AuthorizationConstants`

This allows for local development without Azure Key Vault if needed.

## Security Best Practices

1. **Never commit secrets to source control**
2. Use different Key Vaults for different environments (dev, staging, production)
3. Regularly rotate secrets
4. Use Managed Identity in production environments
5. Grant least-privilege access to Key Vault
6. Enable Key Vault logging and monitoring

## Troubleshooting

### Common Issues

**Issue:** `Authentication failed` error
- **Solution:** Ensure you're authenticated (run `az login` for local dev)

**Issue:** `The user, group or application does not have secrets get permission`
- **Solution:** Grant access policy to your account or managed identity

**Issue:** `KeyVault is not configured` warning in logs
- **Solution:** Set the `KeyVaultName` in `appsettings.json`

### Verify Configuration

Check if you can access Key Vault:

```bash
az keyvault secret list --vault-name <your-keyvault-name>
```

## Additional Resources

- [Azure Key Vault Documentation](https://docs.microsoft.com/azure/key-vault/)
- [DefaultAzureCredential](https://docs.microsoft.com/dotnet/api/azure.identity.defaultazurecredential)
- [Managed Identity](https://docs.microsoft.com/azure/active-directory/managed-identities-azure-resources/)
