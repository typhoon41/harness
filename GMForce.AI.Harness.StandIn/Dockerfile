# Plays Azure Boards, Jira, GitHub, Claude's API and OpenAI's API for the container test. The build context is the repository's root.
ARG DOTNET_SDK=11.0.101-resolute
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK}
WORKDIR /source
COPY Directory.Build.props Directory.Build.targets Directory.Packages.props BannedSymbols.txt .editorconfig ./
COPY GMForce.AI.Harness.StandIn/ GMForce.AI.Harness.StandIn/
RUN dotnet publish GMForce.AI.Harness.StandIn --configuration Release --output /app
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT [ "dotnet", "GMForce.AI.Harness.StandIn.dll" ]
