# ライブラリ・パッケージの検討メモ

このプロジェクトで導入済み，導入を検討中，見送っているライブラリと，その判断理由をまとめる．
ライブラリを追加・削除したら，このファイルとCLAUDE.mdの「技術選択」の表を両方更新する．

最終更新：2026-12-01

## 方針

- 「現場で使われているから」ではなく，**解決したい問題が実際に出てから**入れる
- 追加はブランチで行い，PRの説明欄に「何に困ったか，なぜこれを選んだか」を書く
- 小規模なプロトタイプなので，評価の中心はゲームプレイのコード．ライブラリの組み立てが目立つ構成にしない

## 導入済み

| ライブラリ | 種別 | 導入元 | 用途 | 使用範囲の制限 |
|---|---|---|---|---|
| R3 1.3.1 | OSS（MIT） | NuGetForUnity（コア）＋ git URL（R3.Unity） | イベント通知，UIへの値反映 | 戦闘の状態遷移・攻撃判定・入力受付には使わない |
| UniTask | OSS（MIT） | git URL（リリースタグで固定） | 非同期処理（演出の流れ，シーンの読み込みなど） | 非同期はUniTaskに統一し，`Awaitable` とコルーチンは使わない．戦闘コアには使わない |
| NuGetForUnity | OSS（MIT） | git URL | R3コアをNuGetから導入するため | `Assets/Packages/` はgitで追跡しない（clone後に自動復元） |
| Input System | 公式 | Unity Registry | 入力 | 旧Input Manager（`UnityEngine.Input`）は使わない |
| Cinemachine 3（`com.unity.cinemachine` 6.6.0） | 公式（6.6でコアパッケージ） | Unity同梱．ただし manifest への追加が必要（`unity command package add --name com.unity.cinemachine@6.6.0`） | カメラ，被弾時の揺れ（Impulse） | Cinemachine 2のAPIは使わない |
| Animation Rigging | 公式（6.6でコアパッケージ） | Unity同梱 | IK（視線，足の接地など） | — |
| Unity Pipeline | 公式 | Unity CLI（`unity pipeline install`） | Claude CodeからUnity CLI経由でエディタを操作する | 開発用．配布ビルドではRuntime serverを有効にしない |

## 導入を判断中

現在なし．

## 判断の記録

### UniTask を導入した理由（2026-12-01）

- **判断したこと**：非同期処理の仕組みを，Unity標準の `Awaitable` と UniTask のどちらに統一するか
- **UniTaskを選んだ理由**：
  - 複数の待ちを組み合わせられる（`WhenAll`，`WhenAny`）．例：「攻撃の予兆が終わるか，ボスが怯むか，早い方を待つ」
  - 待ち時間の基準を選べる（`DelayType` で timeScale の影響を受けるか，実時間か）．ヒットストップとの兼ね合いで重要になる
  - フレーム数で待てる（`DelayFrame`）
  - 実行中の非同期処理を一覧で確認できる（UniTask Tracker）
  - コードを書く前に統一しておけば，後から書き換える必要がない
- **`Awaitable` で足りる場面**：次のフレームまで待つ，数秒待つ，といった単純な待機だけの場合．このプロジェクトでは混在を避けるため使わない
- **導入元**：git URL（`https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask`）．リリースタグを付けて固定する

## 必要になったら入れる

| ライブラリ | 種別 | 用途 | 入れる時期の目安 | 注意 |
|---|---|---|---|---|
| Unity Recorder | 公式 | プレイ映像を動画・GIF・連番画像として書き出す | README・ポートフォリオ用の映像を撮る時 | エディタのプレイモード専用．ビルドでは動かない |
| LitMotion | OSS（MIT） | Tween（被弾時の拡大縮小，UIの動きなど） | 演出・UIに着手した時 | Burst，Collections，Mathematicsに依存する |
| Alchemy | OSS | インスペクターの拡張．`Dictionary` などのシリアライズ | フレームデータの調整画面を整えたくなった時 | Odin Inspector（有料）の代わりになる |
| Unity Debug Sheet | OSS | ゲーム内の階層型デバッグメニュー | 当たり判定の表示，スロー再生，無敵などの切り替えが増えた時 | 項目が少ないうちは自作の方が早い |

導入URLは，導入時点で各リポジトリのREADMEを確認する．

## 現時点では入れない（現場の定番として把握しておく）

| ライブラリ | 解決する問題 | 見送る理由 | 再検討する条件 |
|---|---|---|---|
| VContainer | DI（依存する部品を外から渡す）．シングルトンの乱立を防ぎ，テスト時の差し替えを容易にする | 部品の数が少なく過剰 | 部品間の依存関係が追えなくなった時 |
| MessagePipe | 部品間のメッセージ配信（Pub/Sub） | R3の `Subject` で足りる | 配信の種類が増え，DIと合わせて整理したくなった時 |
| MemoryPack | 高速なバイナリシリアライズ | セーブ機能がない | セーブ・ロードを作る時 |
| MasterMemory | マスターデータを読み取り専用の表として扱う | データ量が少なくScriptableObjectで足りる | — |
| ZString，ZLogger | 文字列連結・ログ出力でメモリ確保を発生させない | GCによる引っかかりが問題になっていない | プロファイラでGCが問題になった時 |
| Addressables | アセットの読み込みとメモリ管理 | アセット量が少ない | — |
| Odin Inspector | インスペクターの大幅な拡張（有料） | Alchemyで代替できる | — |
| Animancer Pro | アニメーションをコードから制御する（有料．Lite版はエディタ内のみ） | Mecanimで始める | Animator Controllerの遷移が管理しきれなくなった時 |
| Feel | 演出の統合アセット（有料） | ヒットストップ等の手触りは作品の核なので自作する | — |
| CRI ADX，Wwise，FMOD | オーディオミドルウェア | 音の制御が単純 | — |

## 追加する時の手順

1. ブランチを切る
2. 導入し，Unityのコンソールにエラーが出ていないことを確認する
3. CLAUDE.mdの「技術選択」の表を更新する（使う用途，使わない代替手段）
4. `Assets/` 以下に外部のファイルが置かれる場合は，`.claude/settings.json` の `deny` に `Edit(...)` を追加する
5. このファイルを更新する（導入済みへ移す，判断理由を残す）
6. PRの説明欄に，導入した理由を書いてマージする
