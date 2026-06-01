
dotnet new sln

touch docker-compose.dev.yml


mkdir ./src  ./src/Host/

mkdir ./src/Host/AssetOps.Provider.API/ ./src/Host/AssetOps.Tenant.API/

mkdir ./src/Shared ./src/Modules/

mkdir  Tests/

#----------------------- Modules---------------------------

mkdir ./src/Modules/AssetOps.Tenant.Modules
mkdir ./src/Modules/AssetOps.Provider.Modules

#------------------------------------------

create_module() {
    local module=$1
    local projName=$2

    for layer in Domain Application Infrastructure Presentation
    do
        dotnet new classlib -n "$projName.$layer" -o "$module/$layer"
        dotnet sln add "$module/$layer"
    done
}


#----------------------Provider Modules-----------------------------
mkdir ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module/
mkdir ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module/

#-------------ProviderIdentityAccess--------------

create_module ./src/Modules/AssetOps.Provider.Modules/ProviderIdentityAccess.Module  ProviderIdentityAccess 

#---------TenantManagement---------

create_module ./src/Modules/AssetOps.Provider.Modules/TenantManagement.Module TenantManagement

#---------SubscriptionTierManagement--------------------

create_module ./src/Modules/AssetOps.Provider.Modules/SubscriptionTierManagement.Module SubscriptionTierManagement

#--------------------------SubscriptionLifecycle--------------------------

create_module ./src/Modules/AssetOps.Provider.Modules/SubscriptionLifecycle.Module SubscriptionLifecycle

#--------------------------------Shared--------------------------------------------------
create_module ./src/Modules/AssetOps.Provider.Modules/Provider.Shared.Module Provider.Shared
#----------------------------------------------------------------------------------



dotnet new webapi -o ./src/Host/AssetOps.Provider.API/
dotnet sln add ./src/Host/AssetOps.Provider.API/

dotnet new classlib -o ./src/Shared
dotnet sln add ./src/Shared/

find . -type f -path "**/Class1.cs" -delete

#----------------Print Messages-----------------------------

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
