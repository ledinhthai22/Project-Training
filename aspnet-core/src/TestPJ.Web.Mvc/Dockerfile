FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/TestPJ.Web.Mvc/TestPJ.Web.Mvc.csproj", "src/TestPJ.Web.Mvc/"]
COPY ["src/TestPJ.Web.Core/TestPJ.Web.Core.csproj", "src/TestPJ.Web.Core/"]
COPY ["src/TestPJ.Application/TestPJ.Application.csproj", "src/TestPJ.Application/"]
COPY ["src/TestPJ.Core/TestPJ.Core.csproj", "src/TestPJ.Core/"]
COPY ["src/TestPJ.EntityFrameworkCore/TestPJ.EntityFrameworkCore.csproj", "src/TestPJ.EntityFrameworkCore/"]
WORKDIR "/src/src/TestPJ.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/TestPJ.Web.Mvc", "src/TestPJ.Web.Mvc"]
COPY ["src/TestPJ.Web.Core", "src/TestPJ.Web.Core"]
COPY ["src/TestPJ.Application", "src/TestPJ.Application"]
COPY ["src/TestPJ.Core", "src/TestPJ.Core"]
COPY ["src/TestPJ.EntityFrameworkCore", "src/TestPJ.EntityFrameworkCore"]
WORKDIR "/src/src/TestPJ.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "TestPJ.Web.Mvc.dll"]
