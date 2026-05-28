param(
    [string]$acr = "aksdapracr"
)

$loginServer = "$acr.azurecr.io"
$manifestPath = ".\aks\manifests\actor-demo.yaml"
$manifest = Get-Content $manifestPath -Raw
$manifest = $manifest.Replace("__LOGIN_SERVER__", $loginServer)

# apply the demo resources
kubectl apply -f .\aks\manifests\actorstatestore.yaml
$manifest | kubectl apply -f -

# wait for the workloads to be ready
kubectl rollout status deployment/redis
kubectl rollout status deployment/counteractorservice
kubectl rollout status deployment/greetingactorservice
kubectl rollout status deployment/frontendapi

# show the public service details
kubectl get svc frontendapi