# 概要

- Unityで制作するアクションゲームの小規模プロトタイプ（ゲームプレイ職向けのポートフォリオ）
- 企画と設計判断は `docs/design.md` に書く（必要な時に読む）

## 環境

- Unity 6000.6.5f1 / URP / 入力は Input System のみ
- エディタの操作は Unity CLI（Pipelineパッケージ経由）で行う．Unity AI Assistant は使わない
- Cinemachine は 3.x（名前空間 Unity.Cinemachine）．CM2 のコンポーネント名や API は使わない

## 配置

- 自作のファイルは Assets/\_Project/ 以下に作る．Assets 直下には置かない

## 禁止事項

- .unity / .prefab / .asset / .meta などの YAML アセットをテキストとして編集しない．
  シーンやアセットの変更は Unity CLI かエディタ拡張で行う
- .meta ファイルを作らない（Unity に生成させる）

## 検証

- C# を変更したら，コンパイルエラーとコンソールのエラーがないことを確認してから報告する
- 確認方法は Unity プラグインのスキルに従う

## 進め方

- 複数ファイルにまたがる変更は，plan mode で計画を示してから着手する
- ゲームプレイのコードはブランチで作業し，main へは PR 経由でマージする
- コミットメッセージは日本語
