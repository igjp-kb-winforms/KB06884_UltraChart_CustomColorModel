# UltraChartにカスタムの色を設定する

UltraChart のチャート要素に、`ColorModel` でカスタムの色を指定するサンプルです。
`ColorModel.CustomPalette` に色の配列を設定し、`ColorModel.ModelStyle` を `CustomLinear` にすると、系列の色を指定した色にできます。
このサンプルでは、5 銘柄の曜日別の値を折れ線グラフで表示し、赤、紫、黄、緑、青の色を割り当てています。

詳しい解説は、KB 記事「[UltraChartにカスタムの色を設定する](https://kb.jp.infragistics.com/?p=6884)」を参照してください。

## ポイント

- [Form1.cs](UltraChart_ColorModel/Form1.cs): コンストラクターで `ChartType` を `LineChart` にしてデータをバインドし、`ColorModel.CustomPalette` に `Color` の配列を、`ColorModel.ModelStyle` に `ColorModels.CustomLinear` を設定しています。`getLineData` が、表示するデータの `DataTable` を作ります。

## 実行方法

Visual Studio でソリューション `UltraChart_ColorModel.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics Windows Forms v20.2 (Infragistics4.Win.UltraWinChart.v20.2) を参照しています。参照先の DLL は含まれていないため、Infragistics Ultimate UI for Windows Forms をインストールしたうえで、参照を解決してください。
作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
