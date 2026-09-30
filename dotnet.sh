dotnet new sln
touch docker-compose.dev.yml

mkdir ./src  ./src/Host/

mkdir ./src/Host/AssetOps.Provider.API/ ./src/Host/AssetOps.Tenant.API/

mkdir ./src/shared ./src/Modules/

mkdir  Tests/

# Modules


mkdir ./src/Modules/AssetOps.Tenant.Modules
mkdir ./src/Modules/AssetOps.Provider.Modules

# Provider Modules
mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/

#-------------ProviderIdentityAccess--------------

mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Domain
mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Application
mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Infrastructure
mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Presentation

dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Domain
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Application
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Infrastructure
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Presentation

dotnet sln add ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Domain
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Application
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Infrastructure
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/Presentation

#---------TenantManagement---------

mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Domain
mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Application
mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Infrastructure
mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Presentation

dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Domain
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Application
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Infrastructure
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Presentation

dotnet sln add ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Domain
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Application
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Infrastructure
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/Presentation



#---------SubscriptionTierManagement--------------------


mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Domain
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Application
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Infrastructure
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Presentation

dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Domain
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Application
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Infrastructure
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Presentation

dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Domain
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Application
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Infrastructure
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/Presentation


#--------------------------SubscriptionLifecycle--------------------------

mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Domain
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Application
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Infrastructure
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Presentation

dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Domain
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Application
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Infrastructure
dotnet new classlib -o ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Presentation

dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Domain
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Application
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Infrastructure
dotnet sln add ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/Presentation


dotnet new webapi -o ./src/Host/AssetOps.Provider.API/
dotnet sln add ./src/Host/AssetOps.Provider.API/

find . -type f -path "**/Class1.cs" -delete


echo "-> sln list"
dotnet sln list

echo "-> Dotnet solution is created"
echo "-> Docker compose file is created"
echo "-> Dotnet web API is Created"
echo "-> All main directories are created"
echo "-> All main directories are created"
echo "-> All provider class libraries are created"
echo "-> all all projects are added to sln"
echo "-> all Class1.cs files are deleted"
