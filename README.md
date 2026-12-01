# action-prototype

Unityで制作中の3Dアクションゲームのプロトタイプです．

- **状態**：制作準備中（2026年12月時点）
- **作品の狙いと設計**：[docs/design.md](docs/design.md)

## 開発環境

| 項目                 | 内容                                                                |
| -------------------- | ------------------------------------------------------------------- |
| Unity                | 【要記入：6000.6.Xf1】（`ProjectSettings/ProjectVersion.txt` の版） |
| レンダーパイプライン | URP（Universal Render Pipeline）                                    |
| 入力                 | Input System                                                        |
| 動作確認OS           | Windows 11                                                          |
| 必要なツール         | Git，Git LFS                                                        |

## セットアップ

1. Git LFSを有効にします（このPCで初めて使う場合のみ）．

   ```bash
   git lfs install
   ```

2. リポジトリをcloneします．

   ```bash
   git clone https://github.com/【要記入：ユーザー名】/【要記入：リポジトリ名】.git
   ```

3. Unity Hubの **Add → Add project from disk** でcloneしたフォルダを追加し，上記の版のUnityで開きます．

### 初回起動について

NuGetから導入しているライブラリ（R3とその依存パッケージ）は，リポジトリに含めていません（`Assets/Packages/` は `.gitignore` の対象）．
初回起動時に，NuGetForUnityが `Assets/packages.config` を読んで自動で復元するため，**通常は操作は不要です**．

復元が終わる前にコンパイルが走り，コンパイルエラーのダイアログが表示された場合は，次のように対処してください．

1. ダイアログで **Ignore** を選びます（Safe Modeは選ばない）．
2. NuGetForUnityが裏で復元を行い，完了すると自動で再コンパイルされます．
3. エラーが残る場合は，メニューの **NuGet → Restore Packages** を実行します．

## 使用ライブラリ

| ライブラリ        | 用途                       |
| ----------------- | -------------------------- |
| R3                | イベント通知，UIへの値反映 |
| UniTask           | 非同期処理                 |
| Cinemachine 3     | カメラ                     |
| Input System      | 入力                       |
| Animation Rigging | IK                         |
| NuGetForUnity     | R3をNuGetから導入するため  |

導入の理由，見送ったライブラリとその判断は [docs/libraries.md](docs/libraries.md) にまとめています．

## リポジトリの構成

| パス                    | 内容                                                        |
| ----------------------- | ----------------------------------------------------------- |
| `Assets/_Project/`      | 自作のアセットとコード（作成予定）                          |
| `docs/design.md`        | 作品の狙い，スコープ，設計判断，試遊の記録                  |
| `docs/libraries.md`     | ライブラリの選定と判断の記録                                |
| `CLAUDE.md`             | AIコーディングツール（Claude Code）向けのプロジェクトの指示 |
| `.claude/settings.json` | Claude Codeの権限設定                                       |

## 開発の進め方

- 機能ごとにブランチを切り，Pull Request経由で `main` にマージしています．設計判断はPRの説明欄と [docs/design.md](docs/design.md) に記録しています．
- シーン，プレハブ，`.meta` などのアセットは，Unityエディタ（またはUnity CLI）からのみ変更し，テキストとして直接編集しません．

## AIツールの利用について

開発にはClaude Code（AnthropicのAIコーディングツール）を使用しています．

- 戦闘の状態遷移，攻撃判定，入力受付といったゲームプレイの中核は自分で実装し，Claude Codeには設計案の検討，コードレビュー，エディタ拡張，調べものを主に任せています．
- Claude Codeに与えている指示と制約は `CLAUDE.md` と `.claude/settings.json` で公開しています（シーン等のアセットの直接編集の禁止，ライブラリ追加時の確認など）．

## ライセンス

このリポジトリのコードと自作のアセットは MIT License で公開しています．

使用しているライブラリと外部アセットには，それぞれ元のライセンスや利用規約が適用されます． NuGetとUnity Package Managerで導入するライブラリはリポジトリに含めておらず，各ライブラリのライセンスに従います．
