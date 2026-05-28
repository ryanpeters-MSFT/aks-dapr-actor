param(
    [string]$group = "rg-aks-dapr-actor",
    [string]$location = "eastus2",
    [string]$cluster = "aksdapractor",
    [string]$acr = "aksdapracr",
    [int]$nodeCount = 2,
    [string]$nodeVmSize = "Standard_B4ms"
)

# register the resource providers used by aks extensions
az provider register -n Microsoft.ContainerService
az provider register -n Microsoft.KubernetesConfiguration

# install the aks extension used to enable dapr on the cluster
az extension add --name k8s-extension --upgrade

# create the resource group
az group create -n $group -l $location

# create the container registry for the demo images
az acr create -n $acr -g $group --sku Basic -l $location

# create the aks cluster and attach the registry
az aks create -n $cluster -g $group -l $location --node-count $nodeCount --node-vm-size $nodeVmSize --enable-managed-identity --attach-acr $acr --generate-ssh-keys

# pull cluster credentials into the local kubeconfig
az aks get-credentials -n $cluster -g $group --overwrite-existing

# enable the dapr extension on the cluster
'N' | az k8s-extension create -n dapr -g $group --cluster-name $cluster --cluster-type managedClusters --extension-type Microsoft.Dapr --scope cluster --release-train stable --auto-upgrade-minor-version true