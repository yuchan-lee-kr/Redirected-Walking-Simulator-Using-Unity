**한국어** · [日本語](README.ja.md) · [English](README.en.md)


<h1 align="center">Redirected Walking: Interactive Spatial Experience</h1>
<p align="center">
  <img src="https://img.shields.io/badge/-Unity-000000?style=flat-square&logo=unity&logoColor=white">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&logo=unity&logoColor=white">
</p>

![직선 가상 경로와 곡선 물리 경로를 그린 Redirected Walking 배너](cover.svg)
![Demo](/demo.gif)

“Redirected Walking”, Eurographics 2001
가상공간과 물리 공간의 이동 경로를 함께 보여 주는 Unity 기반 PC 시뮬레이터입니다. 키보드와 마우스로 가상의 숲길을 따라 직진하면, 곡률 설정에 따라 물리 공간에서는 이동 경로가 곡선으로 나타납니다. 두 공간의 이동을 모두 Unity에서 계산하므로 HMD 없이 실행할 수 있습니다.

## 화면 구성

| 화면 | 표시 내용 |
| --- | --- |
| 왼쪽 | 숲길을 이동하는 사용자의 1인칭 시점 |
| 오른쪽 | 방을 위에서 본 모습과 사용자 위치, 최근 15초간의 이동 궤적 |
| 하단 | 현재 게인 설정과 가상·물리 공간의 누적 이동 거리 |

## 주요 기능

- 실행 중 설정 창에서 Redirected Walking(RDW)을 켜거나 끌 수 있습니다.
- **Curvature Gain**은 물리 공간에서 1 m 전진할 때 진행 방향에 더하는 회전각을 정합니다.
- **Translation Gain**은 물리 이동 거리에 대한 가상 이동 거리의 배율을 정합니다.
- 사용자가 방의 벽에 가까워지면 방향 전환을 안내합니다.

## 개발 환경

Unity 6 · C# · Universal Render Pipeline(URP) · Unity Input System

## 향후 개발 목표
-HMD 연동

-충돌 회피 알고리즘 적용(ex:Steer-to-Center,Potential Field,Reset 등)

## 외부 에셋 설치

숲 씬에 필요한 텍스처는 Unity의 외부 패키지에서 가져옵니다. 저장소를 복제한 뒤 패키지를 내 에셋에 추가하고, Unity Package Manager의 **My Assets**에서 다운로드해 임포트하세요. 기본 경로는 `Assets/TerrainDemoScene_URP/`입니다.

[Unity Terrain – URP Demo Scene · Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/unity-terrain-urp-demo-scene-213197)
