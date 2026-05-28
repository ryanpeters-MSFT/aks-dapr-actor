param(
    [string]$group = "rg-aks-dapr-actor",
    [string]$acr = "aksdapracr"
)

$appPath = ".\app"

# build and push the counter actor image
az acr build -r $acr -g $group -t "counteractorservice:latest" -f "app\CounterActorService\Dockerfile" $appPath

# build and push the greeting actor image
az acr build -r $acr -g $group -t "greetingactorservice:latest" -f "app\GreetingActorService\Dockerfile" $appPath

# build and push the frontend api image
az acr build -r $acr -g $group -t "frontendapi:latest" -f "app\FrontendApi\Dockerfile" $appPath