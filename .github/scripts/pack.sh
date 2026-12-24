#!/usr/bin/env bash
set -euo pipefail

version_args=()
if [[ $# -gt 0 ]]; then
  version_args=(-p:Version="$1")
fi

for project in Messager.NET.Core Messager.NET Messager.NET.Autofac Messager.NET.Microsoft.DependencyInjection Messager.NET.PureDI; do
  dotnet pack "Sources/$project/$project.csproj" -c Release -o "${GITHUB_WORKSPACE:-$PWD}/packages" "${version_args[@]}" -p:GeneratePackageOnBuild=false -p:ContinuousIntegrationBuild=true
done
