# Doll Iris Atelier (ドール用虹彩生成・実寸出力ツール) v0.24.0

![Doll Iris Atelier のデスクトップ版。左に左右の虹彩のプレビュー、右に設定タブが並ぶ画面](docs/images/screenshot-desktop.png)

## Overview (English)

**Doll Iris Atelier** is a Windows desktop app (WPF / .NET 10) for designing anime-style irises for doll eyes — ball-jointed dolls (SD / DD / MDD), Obitsu, resin and glass-cabochon eyes — and printing them at exact physical size.

- **Parametric, not AI**: every iris is drawn from geometry and a random seed. The same parameters and seed always give the same result. It works fully offline.
- **Real millimetres**: you set the iris diameter (4–20 mm). The A4 PDF is accurate to ±0.1 mm and has a 1 cm scale on each page, so you can check the print with a ruler.
- **Rich design controls**: color presets and gradients (linear, radial, conic), pupil shapes (round, oval, cat slit, heart, star) with optional gem-cut facets, radial fibers, limbal ring, glitter, aurora and nebula layers, lens-style rings, decorative symbols, highlights, oval / tilted irises, and odd eyes. The right eye is always the mirror image of the left.
- **Compare side by side**: split the preview into up to 9 cells, each with its own design and its own undo history.

### Basic workflow

The app is built around two buttons in the top toolbar:

1. **Design** an iris in the settings tabs (or press the die-icon *Randomize attributes* button for ideas).
2. **⭐ Add to favorites** — keeps the design. Favorites are saved automatically and stay after you restart the app. The design you are editing is *not* saved on its own.
3. **🖨️ Add to A4 sheet** — puts the design on the print sheet. You can also select several favorites in the *History / Favorites* tab and add them all at once.
4. **📄 Export A4 PDF** and print it at **actual size (100%)**.

PNG (600 / 1200 DPI) and SVG export are also available for use in other tools. The user interface is in Japanese.

### Get the app

- **Browser version (no install)**: open <https://warabimochi-succubus-atelier.github.io/doll-iris-atelier/> on your phone, tablet or PC. You can design irises and keep favorites, but printing (PDF / PNG / SVG) needs the desktop app.
- **Windows desktop app**: open the [Releases page](https://github.com/warabimochi-succubus-atelier/doll-iris-atelier/releases), download `DollIrisAtelier-vX.Y.Z-win-x64.zip` from *Assets* of the newest release, unzip it, and run `DollIrisGenerator.exe`. No .NET install is needed. If Windows SmartScreen warns you, choose *More info* → *Run anyway*. See [USER_MANUAL.md](USER_MANUAL.md) for the full manual and [SPECIFICATION.md](SPECIFICATION.md) for the specification (both in Japanese).

---

## 概要

アニメ調のドールアイ用虹彩を、パラメータと乱数シードから自動生成し、A4 印刷用 PDF（±0.1mm 精度）・PNG・SVG に実寸で書き出す Windows 向けデスクトップアプリケーションです。詳しい仕様は [SPECIFICATION.md](SPECIFICATION.md) を参照してください。

### 基本の流れ
1. 設定タブで虹彩を作る（迷ったら **属性ランダム生成**）
2. 気に入ったら **⭐ お気に入りに追加** で残す（編集中のデザインは自動保存されません）
3. 印刷したいデザインを **🖨️ A4シートに追加**（お気に入りからまとめて追加することもできます）
4. **📄 A4 PDF 出力** で書き出し、「実際のサイズ（100%）」で印刷

---

## 📥 使ってみる（ダウンロード）

### ブラウザ版（インストール不要）
**<https://warabimochi-succubus-atelier.github.io/doll-iris-atelier/>** をスマホ・タブレット・PC のブラウザで開くだけで使えます。

- 虹彩のデザインとお気に入りの保存ができます。印刷用の A4 PDF・PNG・SVG の出力はデスクトップ版で行います（お気に入りを `.irisfav.json` で書き出して受け渡せます）
- 一度開けばオフラインでも動きます。ホーム画面に追加するとアプリのように使えます

### Windows デスクトップ版
1. [Releases ページ](https://github.com/warabimochi-succubus-atelier/doll-iris-atelier/releases) を開きます
2. いちばん上（最新）のリリースの **Assets** から `DollIrisAtelier-vX.Y.Z-win-x64.zip` をダウンロードします（`Source code` は開発用なので不要です）
3. zip を右クリック →「すべて展開」で好きな場所に展開します
4. 展開したフォルダーの `DollIrisGenerator.exe` をダブルクリックして起動します

- .NET などの追加インストールは不要です（Windows 10 / 11 の 64 bit 版）
- 「Windows によって PC が保護されました」と表示されたら、「詳細情報」→「実行」を押してください（署名していないアプリのため表示されます）
- 新しい版に更新するときは、同じ手順で新しい zip をダウンロードして展開し直します。お気に入りは exe とは別の場所に保存されているので、そのまま引き継がれます

### コマンドライン版（一括書き出し）
デザインファイル（JSON）のひな形作りと検査、SVG・PNG・A4 PDF の一括書き出しを、コマンドで行えます（Windows 用）。同じ Releases ページの `DollIrisAtelier-vX.Y.Z-cli-win-x64.zip` を展開して使います（.NET のインストールは不要です）。
```powershell
.\DollIrisCli.exe validate my-design.json
.\DollIrisCli.exe svg favorites.irisfav.json -o .\svg
.\DollIrisCli.exe pdf favorites.irisfav.json --template 1-4
.\DollIrisCli.exe template --preset サクラ -o sakura.json
```
描画はアプリと同じ数式・同じ処理で行い（出力はアプリと同じになります）、画像生成 AI は使いません。通信もしません。使い方は `DollIrisCli.exe --help` と [USER_MANUAL.md](USER_MANUAL.md) の 5 章にあります。

---

## 🌟 主な機能

### 1. 楕円虹彩対応 (Support for Elliptical Irises)
- 正円（Circle）、縦長楕円（Vertical Oval）、横長楕円（Horizontal Oval）に対応。
- 楕円の縦横比率（0.60〜2.00）を細かく制御可能。
- **楕円チルト（傾き角度）対応**: `-45°〜+45°` のチルト角度を指定可能。右目は自動的に鏡像チルト（対称角度）に同期します。

### 2. レンズの効果 (Lens Effects)
- ドールアイの透明なドームが光を集める効果を描画。
- 中心の光、光の向きと反対側に出る集光（三日月・丸）、外輪のすぐ内側の縁の屈折を調整可能。

### 3. オッドアイテンプレート対応 (Odd-Eye Templates)
- 左右異色瞳（オッドアイ）のワンクリックテンプレートを搭載：
  - サファイア ＆ ゴールド (蒼金)
  - ルビー ＆ サファイア (紅蒼)
  - アメジスト ＆ エメラルド (紫翠)
  - ローズピンク ＆ シルバー (桜銀)
  - アンバー ＆ キャットグリーン (猫目双色)
- 右目専用のベース色・内周色・外周色・ライン色・反射光色の個別指定に対応（サイズ・形状・位置整合性は完全同期）。

### 4. 虹彩プリセット共有 (Shared Iris Presets)
- 現在のデザインの見た目（サイズ・形状・傾き・シード・オッドアイ以外のすべて。色・瞳孔・放射ライン・ラメ・外輪・オーロラ層・星雲・ハイライト・装飾記号・レンズの効果）をワンクリックで新規プリセット登録可能。
- **プリセットのエクスポート & インポート**: プリセットを JSON ファイル（`*.irispalette.json`）として書き出し・読み込みでき、他のドール作家との共有が可能。

### 5. SVG 出力 (SVG Export)
- 現在のパラメータから W3C SVG ベクターデータを生成し、Illustrator・Inkscape など他のツール用に出力（アプリでの SVG の読み込み・編集には対応しません）。
- 上部ツールバーの「💾 SVG 保存」でファイル書き出し、「📋 SVG コピー」でクリップボードへコピー。

### 6. PDF テンプレート追加 (Addition of PDF Templates)
- 用途やドール規格に応じた 6 種類の専用レイアウトテンプレートを搭載：
  1. **標準レイアウト (自動面付け)**: サイズと余白から最適な配置数を自動計算。
  2. **1/3 ドール向けシート (SD / DD / 虹彩 10〜12mm)**: レジン盛りやカボション作業用の余白を広く取った 4列×8行。
  3. **1/4 ドール向けシート (MDD / 虹彩 8〜10mm)**: 5列×10行の高密度配置。
  4. **1/6 ドール向けシート (オビツ / 虹彩 5〜7mm)**: 8列×13行の大容量配置。
  5. **クラフトパンチ専用グリッド (穴あけ器用)**: 市販の小型円形パンチ（虹彩 12mm まで）の挿入口に合わせた等間隔配置（4列×7行）。
  6. **カラー見本・試作用シート**: 光沢写真用紙等でのプリンター発色確認用。

### 7. 生成履歴管理 (Generation History Management)
- 変更操作やシード更新の履歴を自動タイムライン記録。
- **Undo (元に戻す) / Redo (やり直す)** を完備。
- 過去の任意の生成ステートをワンクリックで瞬時に復元。

### 8. お気に入り登録 (Ability to Save Favorites)
- 気に入った虹彩デザインを「⭐ お気に入りに追加」ボタンでワンクリック保存（自動で保存され、次回起動時も残ります）。
- お気に入り一覧パネルからベース色・名前・日時を確認してワンクリックで復元。複製・削除も可能。
- 複数のお気に入りを選んで、まとめて A4 シートに追加可能（すでにシートにあるデザインは数量 +1）。
- お気に入り一覧のインポート／エクスポート（`*.irisfav.json`）に対応。デザイン単体の JSON もインポート可能。

---

## 📖 ユーザーマニュアル

操作方法は [USER_MANUAL.md](USER_MANUAL.md) を参照してください。

デザインは数値と色を並べた JSON ファイルで表せます。手で書いたり、スクリプトや AI チャットで作ったりするための形式の説明は [デザインファイル（JSON）の書き方](docs/DESIGN_JSON_FORMAT.md) にあります（描画はすべてアプリ内の数式で行い、画像生成 AI は使いません）。

---

## 🚀 起動方法

### 実行ファイルを直接起動
```powershell
.\DollIrisGenerator\bin\Release\net10.0-windows\DollIrisGenerator.exe
```

### dotnet で起動
```powershell
dotnet run --project .\DollIrisGenerator
```

コマンドライン版は `dotnet run --project .\DollIrisGenerator.Cli -- --help` で動かせます。

---

## 🧪 テストの実行

```powershell
dotnet test .\DollIrisGenerator.Tests
```
`main` へのプルリクエストでは、同じテストが GitHub Actions でも自動実行されます。主な対象: 楕円チルト、レンズの効果、オッドアイ、パレット共有、PDFテンプレート、履歴・Undo/Redo（スライダー操作を含む）、お気に入り、JSON復元、SVG XML妥当性、A4 PDF生成（面付け・改ページ・異なるサイズの混在・日本語ラベル）、PNG/PDF画像の描画内容、傾けた楕円の出力とカットライン、線幅の実寸連動、1cm スケール、用紙からのはみ出し検出、±0.1mm精度計算、読み込みファイルの安全性（サイズ上限・値の範囲）、お気に入りのデータ保護。

---

## 🛠️ ビルドと配布

必要なもの: Windows、.NET 10 SDK（バージョンは `global.json` を参照）

### ビルド
```powershell
dotnet build .\DollIrisGenerator --configuration Release
```

デザインの計算と SVG 出力は WPF に依存しない `DollIrisGenerator.Core`（`net10.0`）に、PNG・A4 PDF の出力は `DollIrisGenerator.Rendering`（`net10.0-windows`）にまとめてあり、アプリとコマンドライン版 `DollIrisGenerator.Cli` はそれを参照します（構成は [SPECIFICATION.md](SPECIFICATION.md) の 2.3）。

### リリース（GitHub Actions）
`DollIrisGenerator.csproj`・`DollIrisGenerator.Web.csproj`・`DollIrisGenerator.Cli.csproj` の `<Version>` を上げて `main` に入れたら、そのコミットにバージョンのタグを付けて push します。
```powershell
git tag v0.24.0
git push origin v0.24.0
```
`.github/workflows/release.yml` がテストと発行を行い、`DollIrisAtelier-v0.24.0-win-x64.zip`（`DollIrisGenerator.exe`）と、コマンドライン版の `DollIrisAtelier-v0.24.0-cli-win-x64.zip`（`DollIrisCli.exe`）を、そのタグの GitHub Release に添付します。どちらの zip にも、exe と同じ文書（利用者向けの [docs/README_DIST.md](docs/README_DIST.md) を `README.md` として、USER_MANUAL.md、docs/DESIGN_JSON_FORMAT.md、LICENSE、NOTICE.md、`third_party/resvg/` の resvg のライセンス）が入ります。文書はリポジトリと同じ配置にするので、文書の間のリンクは zip の中でもつながります。`v0.25.0-beta` のように `-` の後に続きのあるタグはプレリリース、`v0.24.1` のような普通のタグは通常のリリース（Latest）になり、リリースノートは前のタグからのプルリクエストで作られます。タグと `<Version>` が一致しないときは失敗します。

### 配布用ファイルの作成（手元で作る場合）
.NET のインストールが不要な、exe 1 つの形式です（リリースと同じ設定）。出力された `dist\DollIrisAtelier` フォルダーに、リリースの zip と同じ文書（`release.yml` の Zip の手順を参照）を加えて配布します。
```powershell
dotnet publish .\DollIrisGenerator --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none --output .\dist\DollIrisAtelier
```

配布先に .NET 10 デスクトップランタイムがある場合は、`--self-contained false` でサイズを小さくできます。

---

## 📱 ブラウザ版 (PWA)

スマホやタブレットのブラウザで虹彩をデザインし、デスクトップ版で印刷するための版です（`DollIrisGenerator.Web`、Blazor WebAssembly）。
デザインの計算はデスクトップ版と同じ `DollIrisGenerator.Core` を使うので、同じパラメータからは同じ模様になります。

- **できること**: パラメータ編集とプレビュー、虹彩プリセット・オッドアイテンプレート、ランダム生成、元に戻す／やり直す、お気に入り（ブラウザ内に保存）
- **デスクトップ版への受け渡し**: 「お気に入り」タブで `.irisfav.json` を書き出し、デスクトップ版の「履歴・お気に入り」タブの「📥 インポート」で読み込みます。デスクトップ版で書き出したファイルもブラウザ版で読み込めます
- **できないこと**: A4 PDF・PNG・SVG の出力（印刷はデスクトップ版で行います）
- 一度開けばオフラインでも動きます。外部への通信はしません（アプリ自身の更新の確認だけ）。お気に入りはこの端末のブラウザにだけ保存されるので、残したいものは書き出しておいてください

### ローカルで起動
```powershell
dotnet run --project .\DollIrisGenerator.Web
```
表示された URL（既定は http://localhost:5062）をブラウザで開きます。

### GitHub Pages での公開（GitHub Actions）
`main` が更新されるたびに、`.github/workflows/pages.yml` が発行して GitHub Pages（`https://<ユーザー>.github.io/<リポジトリ>/`）に公開します。最初に一度だけ、リポジトリの Settings → Pages → Build and deployment の Source を「GitHub Actions」にしてください。Actions タブの「Deploy browser version」から手動でも実行できます。開いている端末には、次に開いたときに Service Worker が新しい版を取り込みます。

### 配布用ファイルの作成（手元で作る場合）
発行では .NET のコードを WebAssembly に事前コンパイル（AOT）します。初回だけ wasm-tools ワークロードを入れてください（`dotnet build` / `dotnet run` には不要です）。
```powershell
dotnet workload install wasm-tools
```
```powershell
dotnet publish .\DollIrisGenerator.Web --configuration Release --output .\dist\web
```
発行には数分かかります。プレビューの再描画は AOT なしの約 1.6 倍（星雲の計算は約 4 倍）速くなり、代わりにダウンロードは約 2.3 倍（Brotli 圧縮で約 2.1 MB → 約 4.9 MB）になります。

`dist\web\wwwroot` の中身を、そのまま静的ファイルとして HTTPS で公開します。サイトのルートでも、サブフォルダー（GitHub Pages の `https://<ユーザー>.github.io/<リポジトリ>/` など）でも、ファイルを書き換えずに動きます。発行後にファイルを書き換えないでください（Service Worker が `service-worker-assets.js` に記録されたハッシュと照合するため、書き換えるとオフラインで使えなくなります）。GitHub Actions を使わずにブランチから GitHub Pages に公開する場合は、公開するフォルダーのルートに空の `.nojekyll` ファイルも置いてください（置かないと Jekyll が `_` で始まる `_framework` フォルダーを公開から外し、アプリが起動しません）。

`index.html` には、アプリ自身のファイル以外を読み込ませない CSP（Content-Security-Policy）を `<meta>` で入れてあります。ヘッダーを設定できるサーバーで公開する場合は、他のサイトに埋め込まれないよう `Content-Security-Policy: frame-ancestors 'none'` も付けてください（`<meta>` では効きません）。

---

## 📄 ライセンス

[MIT License](LICENSE) のもとで公開しています。ただし、ロゴとアイコンは対象外です。詳しくは [NOTICE.md](NOTICE.md) を参照してください。
