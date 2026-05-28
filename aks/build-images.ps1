param(
    [string]$group = "rg-aks-dapr-actor",
    [string]$acr = "aksdapracr"
)

$repoRoot = Split-Path $PSScriptRoot -Parent
$appPath = Join-Path $repoRoot "app"

# build and push the counter actor image
az acr build -r $acr -g $group -t "counteractorservice:latest" -f "CounterActorService/Dockerfile" $appPath

# build and push the greeting actor image
az acr build -r $acr -g $group -t "greetingactorservice:latest" -f "GreetingActorService/Dockerfile" $appPath

# build and push the frontend api image
az acr build -r $acr -g $group -t "frontendapi:latest" -f "FrontendApi/Dockerfile" $appPath