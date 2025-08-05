# .NET SDK 8.0のイメージを使用
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# プロジェクトファイルをコピー（後で作成）
COPY *.csproj ./
RUN dotnet restore

# ソースコードをコピー
COPY . ./
RUN dotnet publish -c Release -o out

# ランタイムイメージ
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build-env /app/out .
ENTRYPOINT ["dotnet", "HelloWorld.dll"]