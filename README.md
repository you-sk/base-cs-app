# C# Docker Application

Docker上で動作するC#アプリケーション開発環境のサンプルです。

## 概要

このプロジェクトは、Docker環境でC#アプリケーションをビルド・実行するための基本的な構成を提供します。
.NET 8.0を使用し、マルチステージビルドによる最適化されたDockerイメージを作成します。

## 必要な環境

- Docker
- Docker Compose (オプション)

## プロジェクト構成

```
.
├── Dockerfile          # マルチステージビルド用Dockerfile
├── docker-compose.yml  # Docker Compose設定ファイル
├── Program.cs          # メインプログラム（Hello World + LINQサンプル起動）
├── LinqSample.cs      # LINQを使用したCSV処理サンプル
├── products.csv       # サンプルデータ（30件の商品情報）
├── HelloWorld.csproj   # .NET プロジェクトファイル
├── .dockerignore       # Dockerビルド時の除外ファイル設定
├── LICENSE            # MITライセンス
└── README.md          # このファイル
```

## 使用方法

### Dockerを使用した実行

1. Dockerイメージをビルド
```bash
docker build -t cs-hello-world .
```

2. コンテナを実行
```bash
docker run cs-hello-world
```

### Docker Composeを使用した実行

```bash
docker-compose up
```

### LINQサンプルの実行

LINQを使用したCSVファイル処理のサンプルが含まれています：

```bash
# Dockerを使用
docker run -v $(pwd):/app cs-hello-world dotnet run -- --linq

# または開発環境で直接実行
dotnet run -- --linq
```

このサンプルでは以下の処理を行います：
- CSVファイル（products.csv）から商品データを読み込み
- 価格順でのソート
- カテゴリー別の集計
- 在庫が少ない商品の抽出
- 最も在庫価値の高いカテゴリーの特定

## 開発環境での使用

開発時は、ボリュームマウントを使用してソースコードの変更を即座に反映できます：

```bash
docker run -v $(pwd):/app -w /app mcr.microsoft.com/dotnet/sdk:8.0 dotnet run
```

## 技術スタック

- **.NET 8.0**: 最新のLTS版.NETランタイム
- **Docker**: コンテナ化による環境の標準化
- **マルチステージビルド**: 最小限のランタイムイメージサイズ

## ライセンス

このプロジェクトはMITライセンスの下で公開されています。詳細は[LICENSE](LICENSE)ファイルを参照してください。