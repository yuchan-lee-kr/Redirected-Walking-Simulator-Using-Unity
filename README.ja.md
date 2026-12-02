[한국어](README.md) · 日本語 · [English](README.en.md)
<h1 align="center">Redirected Walking: Interactive Spatial Experience</h1>
<p align="center">
  <img src="https://img.shields.io/badge/-Unity-000000?style=flat-square&amp;logo=unity&amp;logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&amp;logo=unity&amp;logoColor=white" alt="C#">
</p>

![Redirected Walking Simulator](cover.svg)

“Redirected Walking”, Eurographics 2001
仮想空間と物理空間の移動経路を並べて表示する、Unity製のPC向けシミュレーターです。キーボードとマウスで仮想の森の小道をまっすぐ進むと、曲率の設定に応じて、物理空間での軌跡が弧を描きます。どちらの空間での移動もUnity上で計算するため、ヘッドマウントディスプレイ（HMD）がなくても利用できます。
![Demo](demo.gif)


画面構成
画面	表示内容
左側	森の小道を進むユーザーの一人称視点
右側	部屋を上から見た図、ユーザーの位置、直近15秒間の移動軌跡
下部	現在のゲイン設定と、仮想空間・物理空間それぞれの累積移動距離


主な機能
- 実行中に設定画面でリダイレクテッドウォーキング（RDW）のオン・オフを切り替えられます。
- Curvature Gain で、物理空間を1 m進むごとに進行方向に加える回転角を設定できます。
- Translation Gain で、物理空間の移動距離に対する仮想空間の移動距離の倍率を設定できます。
- 部屋の壁に近づくと、方向転換を促すメッセージが表示されます。

開発環境

Unity 6 · C# · Universal Render Pipeline（URP）· Unity Input System

今後の開発予定
- HMDとの連携
- Steer-to-Centerやポテンシャル場による進行方向の誘導、リセット手法を用いた衝突回避の実装
  
外部アセットの導入
森のシーンで使用するテクスチャは、Unityの外部アセットパッケージに含まれています。リポジトリをクローンした後、Unity Asset Storeでパッケージをマイアセットに追加し、Unity Package Managerの My Assets からダウンロードしてインポートしてください。既定のインポート先は Assets/TerrainDemoScene_URP/ です。

Unity Terrain – URP Demo Scene · Unity Asset Store