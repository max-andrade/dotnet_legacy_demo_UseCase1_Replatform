# Use Case 1 - Replatform .NET Application

This document outlines the steps that are needed to demonstrate the replatforming of a **.NET** Application using the following tools:

- **Azure Migrate**: To assess the current on-premises application landscape.

- **GitHub Copilot app modernization - upgrade for .NET**: To modernize the .NET application. Available as a Visual Studio extension.

  
  

The demo covers 3 main steps:

1. **Discover and Assess**: Use Azure Migrate to assess the current on-premises application landscape.

2. **Modernize**: Use the GitHub Copilot app modernization - upgrade for .NET to modernize the .NET application.

3. **Deploy**: Deploy the modernized application to Azure App Service.

  

## Step 1: Discover and Assess

1. Open the Azure Migrate project in the Azure portal. (https://portal.azure.com/ --> All Services --> Azure Migrate)

2. Under Migration Goals, select Servers, Databases, and Web Apps.

3. Under "Azure Migrate: Discovery and assessment", Click on Discovered servers to view the list of discovered servers.

![Discovered Servers](./images/discovered_servers.png)

4. In the filter set the appliance name to "appl-mig-new" to view the servers discovered by the appliance.

![Filter Appliance Name](./images/filter_appliance_name.png)

5. Click on the DB Instances count to view the list of discovered databases.

6. Click on the Web Apps count to view the list of discovered web applications.

7. Go back to "Azure Migrate: Discovery and assessment".

8. Click on assessments to view the list of assessments.

9. Click on the assessment name to view the assessment details.

10. Review the webapp assessment details, including the estimated cost of running the application in Azure.

![Web App Assessment](./images/web_app_assessment.png)

![Azure App Service Code Assessment](./images/azure_app_service_code_assessment.png)

11. Review the database assessment details, including the estimated cost of running the database in Azure.

![Database Assessment](./images/database_assessment.png)

![DB Readiness](./images/db_readiness.png)

  

## Step 2: Modernize

1. Open Visual Studio.

2. Select the **Extensions** > **Manage Extensions** menu to open **Extension Manager**.

    ![visual-studio-extension](./images/visual-studio-extension.png)


3. Select the **Browse** tab.
4. Enter `GitHub Copilot app modernization` into the search box.
5. Select **GitHub Copilot app modernization**, and then select **Install**.
    ![visual-studio-manage-extensions](./images/visual-studio-manage-extensions.png)
6. Once the extension finishes downloading, close Visual Studio to automatically start the installation.

    ![install-prompt](./images/install-prompt.png)
    
    ![install-prompt](./images/install-complete-prompt.png)

7. Select **Modify** and follow the instructions to install the extension.

8. Fork the .NET Legacy Application from Azure DevOps to a new repository in the same project.

    - The repository can be found at: https://dev.azure.com/ADOSDLCTest/AppModernization/_git/dotnet_legacy_demo

9. Open the forked repository in Visual Studio.

10. Open the Visual Studio and select the project repository folder
11. open the Solution Explorer -> Right Click on the Solution -> Select upgrade with GitHub Copilot -> then follow accordingly.
    ![github-copilot-select](./images/github-copilot-select.png)
    
    ![github-copilot-1](./images/github-copilot-1.png)

    ![github-copilot-1](./images/github-copilot-2.png)

    ![github-copilot-1](./images/github-copilot-3.png)

    ![github-copilot-1](./images/github-copilot-4.png)

    ![github-copilot-1](./images/github-copilot-5.png)

    ![github-copilot-1](./images/github-copilot-6.png)

12. It will create a Upgrade plan, adjust it if needed.

    ![dotnet-upgrade-plan](./images/dotnet-upgrade-plan.png)

13. Click on "Continue" to start the assessment.
14. Review the assessment results, which will provide insights into the application's architecture, dependencies, and potential modernization opportunities.
15. Click on "Upgrade" to upgrade the application to the latest version of .NET.

16. Review the changes made by the upgrade process.
    ![dotnet-upgrade-report](./images/dotnet-upgrade-report.png)

17. Push changes to the forked repository.

  

## Step 3: Deploy

1. Navigate to the Azure DevOps project where the forked repository is located https://dev.azure.com/ADOSDLCTest/AppModernization/_build.

2. Open the "Pipelines" section and run the following pipelines in the same order as below:

    - **Database Assessment and Migration**: These pipelines will assess the database and migrate it to Azure SQL Database.

      1. DOTNET_DEMO_legacy_DMA_Assessment

      2. DOTNET_DEMO_upgraded_Db_azure_migration
- **.NET Application Deployment**: This pipeline will deploy the modernized .NET application to Azure App Service.
    1. DOTNET_DEMO_upgraded_AppMigratetoazure

    2. Monitor the pipeline runs to ensure that the deployment is successful.

    3. Once the pipelines have completed successfully, navigate to the Azure portal and verify that the modernized .NET application is running in Azure App Service.

    4. Open the URL of the deployed application to verify that it is functioning as expected https://onlinestore-app-demo.azurewebsites.net