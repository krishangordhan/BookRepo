$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

minikube start --profile bookrepo --driver docker --memory 4g --kubernetes-version v1.37.0
kubectl --context bookrepo apply -f "$PSScriptRoot/../deploy/namespace.yaml"
kubectl --context bookrepo apply -f "$PSScriptRoot/../deploy/postgres.yaml"
kubectl --context bookrepo -n bookrepo rollout status statefulset/postgres --timeout 5m
