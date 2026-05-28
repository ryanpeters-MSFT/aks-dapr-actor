param(
    [string]$group = "rg-aks-dapr-actor",
    [string]$cluster = "aksdapractor",
    [string]$acr = "aksdapracr"
)

$loginServer = az acr show -n $acr -g $group --query loginServer -o tsv
$manifestPath = ".\manifests\actor-demo.yaml"
$componentPath = ".\manifests\actorstatestore.yaml"
$manifest = Get-Content $manifestPath -Raw
$manifest = $manifest.Replace("__LOGIN_SERVER__", $loginServer)
$tempPath = Join-Path $env:TEMP "actor-demo.yaml"

# refresh kubeconfig for the target cluster
az aks get-credentials -n $cluster -g $group --overwrite-existing

# apply the demo resources
Set-Content -Path $tempPath -Value $manifest
kubectl apply -f $componentPath
kubectl apply -f $tempPath
Remove-Item $tempPath -Force

# wait for the workloads to be ready
kubectl rollout status deployment/redis
kubectl rollout status deployment/counteractorservice
kubectl rollout status deployment/greetingactorservice
kubectl rollout status deployment/frontendapi

# show the public service details
kubectl get svc frontendapi