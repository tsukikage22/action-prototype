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
- ゲームプレイの中核（プレイヤーの操作，戦闘の状態遷移，攻撃判定，敵の行動）は私が実装する．Claudeは設計案の提示，レビュー，説明を担当し，私が明示的に頼んだ場合のみ実装する

## 技術選択

用途ごとに使うものを固定する．表にないライブラリを追加・使用する場合は，先に提案して確認を取る．

| 用途                               | 使う                                 | 使わない                               |
| ---------------------------------- | ------------------------------------ | -------------------------------------- |
| イベント通知，UIへの値反映         | R3（`using R3;`）                    | UniRx，C#の `event` の多用             |
| 戦闘の状態遷移，攻撃判定，入力受付 | 明示的なステートマシン（自作）       | R3                                     |
| 非同期の待機                       | UniTask                              | `Awaitable`，コルーチン                |
| 入力                               | Input System                         | `UnityEngine.Input`（旧Input Manager） |
| カメラ                             | Cinemachine 3（`Unity.Cinemachine`） | Cinemachine 2のAPI                     |

## R3を使う時

- 購読は `AddTo(this)` などで，必ずオブジェクトの寿命に結びつける
- 時間系のオペレーターを使う時は，ヒットストップ（timeScaleの変更）の影響を受けるべきかを明記し，TimeProvider / FrameProvider を意図して選ぶ
- R3にはUniRxと名前や挙動が異なるAPIがある．不確かなAPIは推測せず，`Assets/Packages/R3.*/lib/` 以下の `R3.xml` と，`Library/PackageCache/` 内のR3.Unityのソースで確認する

## UniTaskを使う時

- 非同期メソッドには CancellationToken を渡す．MonoBehaviour の処理では `destroyCancellationToken` を使い，破棄後に処理が続かないようにする
- `async void` は使わない．完了を待たずに開始する処理は `UniTaskVoid` を返し，呼び出し側で `.Forget()` する
- `UniTask.Delay` などで待つ時は，ヒットストップの影響を受けるべきかを考え，`DelayType` を明示する
- 同じ UniTask を2回 await しない（必要な場合は `.Preserve()` を使う）
- 不確かなAPIは推測せず，`Library/PackageCache/` 内の UniTask のソースで確認する

## 参照資料（必要な時に読む）

- ライブラリの追加・削除を検討する時：`docs/libraries.md` を読み，見送った理由と再検討の条件を踏まえて提案する．導入は私の指示を待つ
- 作品の企画と設計判断（作成中）：`docs/design.md`
