# screen-spoiler

Windowsに常駐し、**Ctrl+Altを押しながら左クリック**した場所の色を `#RRGGBB` 形式でクリップボードにコピーするツールです。

- 色を取るときのクリックは、下にあるアプリには伝わりません。
- 起動するとタスクトレイに入ります。終了するには、トレイアイコンを右クリックして「終了」を選びます。

## 使い方

1. [Releases](https://github.com/ken-is-engineer/screen-spoiler/releases) から `ScreenSpoiler.exe` をダウンロードします。
2. ダブルクリックで起動します。署名がないため「WindowsによってPCが保護されました」と出ることがあります。その場合は「詳細情報」から「実行」を選びます。
3. Ctrl+Altを押しながら左クリックし、好きな場所に貼り付けます。

## 制限

- 管理者として実行中のアプリの上では反応しません。使いたい場合は、このツールも管理者として実行してください。

## 開発

[.NET 10 SDK](https://dotnet.microsoft.com/download) が必要です。

```powershell
dotnet run --project src/ScreenSpoiler
dotnet test tests/ScreenSpoiler.Tests
```

`dotnet test` は実際にマウスを動かして確認するので、実行中は操作しないでください。

1つのexeにまとめる場合:

```powershell
dotnet publish src/ScreenSpoiler -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o artifacts
```
