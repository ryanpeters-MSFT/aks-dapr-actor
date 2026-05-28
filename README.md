# AKS Dapr actor demo

This repo provisions an AKS cluster with the Dapr extension enabled, builds a small .NET 10 actor sample into Azure Container Registry, and deploys it behind a public load balancer.

The application lives in the `app` folder and contains three services:

- `CounterActorService` hosts a stateful counter actor.
- `GreetingActorService` hosts a stateful greeting actor.
- `FrontendApi` calls both actors through Dapr and exposes the demo endpoint.

The `aks` folder contains the infrastructure and deployment scripts.

## 1. Provision AKS and ACR

Run the setup script from the repo root:

```powershell
.\aks\setup.ps1
```

Optional parameters are available if you want to override the default resource names:

```powershell
.\aks\setup.ps1 -group rg-aks-dapr-actor -location eastus2 -cluster aksdapractor -acr aksdapracr
```

The script does the following:

- creates the resource group
- creates the ACR used to store the demo images
- creates the AKS cluster and attaches the ACR
- merges the cluster credentials into the local kubeconfig
- enables the Dapr AKS extension

Current defaults:

- resource group: `rg-aks-dapr-actor`
- location: `eastus2`
- cluster: `aksdapractor`
- ACR: `aksdapracr`
- node count: `2`
- node size: `Standard_B4ms`

## 2. Build and push the container images

Build the three images directly in ACR:

```powershell
.\aks\build-images.ps1
```

If you want to target a different registry name explicitly:

```powershell
.\aks\build-images.ps1 -group rg-aks-dapr-actor -acr aksdapracr
```

Current defaults:

- resource group: `rg-aks-dapr-actor`
- ACR: `aksdapracr`

This script runs these ACR builds:

```powershell
az acr build -r <acrName> -g <group> -t counteractorservice:latest -f app\CounterActorService\Dockerfile .\app
az acr build -r <acrName> -g <group> -t greetingactorservice:latest -f app\GreetingActorService\Dockerfile .\app
az acr build -r <acrName> -g <group> -t frontendapi:latest -f app\FrontendApi\Dockerfile .\app
```

## 3. Deploy the actor workloads and expose the API

Deploy the manifests and create the public load balancer service:

```powershell
.\aks\deploy.ps1
```

Optional parameters:

```powershell
.\aks\deploy.ps1 -acr aksdapracr
```

This script assumes your current `kubectl` context already points at the AKS cluster. After running `setup.ps1`, that context is already configured.

Current defaults:

- ACR: `aksdapracr`
- image host format: `<acr>.azurecr.io`
- namespace: `default`

This deployment includes:

- a Redis pod and service used as the Dapr actor state store
- a Dapr Redis component with `actorStateStore=true`
- the two actor services
- the frontend API
- the `default` namespace
- a `LoadBalancer` service named `frontendapi`

Current replica counts in `aks/demo.yaml`:

- `redis`: `1`
- `counteractorservice`: `3`
- `greetingactorservice`: `3`
- `frontendapi`: `3`

Under the covers, `deploy.ps1` streams the rendered `aks/demo.yaml` into `kubectl apply -f -` after replacing `__LOGIN_SERVER__` with `<acr>.azurecr.io`. The manifest starts with the Dapr `actorstatestore` component and then defines the Redis, actor-service, and frontend resources.

## 4. Call the demo

Get the public IP:

```powershell
$ip = kubectl get svc frontendapi -o jsonpath='{.status.loadBalancer.ingress[0].ip}'
```

Send a request that exercises both actors:

```powershell
Invoke-RestMethod -Method Post -Uri "http://$ip/demo/demo1" -ContentType "application/json" -Body '{"name":"Dapr","amount":1}'
```

Read the current actor state back:

```powershell
Invoke-RestMethod -Method Get -Uri "http://$ip/demo/demo1"
```

If the external IP is pending, wait a few minutes and run the `kubectl get svc` command again.

## 5. View logs

You can view logs across multiple pods by using a Kubernetes label selector with `kubectl logs`.

This repo also includes a helper script that aggregates the application-container logs for the two actor services across replicas:

```powershell
.\aks\logs.ps1
```

The script follows logs continuously and uses a fixed tail size of 100 lines for:

- `counteractorservice`
- `greetingactorservice`

To watch the actor flow across both actor services and their Dapr sidecars:

```powershell
kubectl logs -l "app in (counteractorservice,greetingactorservice)" --all-containers=true --tail=200 -f --max-log-requests=10
```

If you only want the application containers:

```powershell
kubectl logs -l "app in (counteractorservice,greetingactorservice)" -c counteractorservice --tail=200
kubectl logs -l "app in (greetingactorservice)" -c greetingactorservice --tail=200
```

## Project layout

- `app/ActorContracts` shared actor interfaces and records
- `app/CounterActorService` counter actor host
- `app/GreetingActorService` greeting actor host
- `app/FrontendApi` public API that calls both actors
- `aks/setup.ps1` AKS and ACR provisioning
- `aks/build-images.ps1` ACR image builds
- `aks/deploy.ps1` Kubernetes deployment
- `aks/logs.ps1` aggregated actor application logs across replicas
- `aks/demo.yaml` Kubernetes resources for the demo
