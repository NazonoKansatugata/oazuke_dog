# Unity Editor作業ログ

この文書は、コード変更だけでは再現できないUnity Editor上の操作を記録する。

## 記録ルール

実装ごとに以下の形式で追記する。

```markdown
## YYYY-MM-DD: 実装名

### 自動で作成・変更されたもの

- 変更ファイル
- 追加Script
- 変更したSceneやPrefab

### Unity Editorで必要な操作

1. 操作
2. 操作

### Inspector設定

- GameObject / Component
- 設定項目と値

### Animator / Input System / Asset設定

- 必要な設定

### 確認手順

1. Play Modeへ入る
2. 操作と期待結果を確認する
```

操作が不要な場合も「不要」と明記する。

## 2026-12-01: 仕様書・実装計画の作成

### 自動で作成・変更されたもの

- ゲーム仕様書
- 実装計画
- プロジェクト文書README
- 本作業ログ

### Unity Editorで必要な操作

今回は文書のみの追加のため、不要。

### Inspector設定

なし。

### Animator / Input System / Asset設定

なし。

### 確認手順

1. `documents` フォルダを確認する。
2. 仕様書、実装計画、作業ログが表示できることを確認する。

## 2026-12-01: Phase 1 画面基盤・入力

### 自動で作成・変更されたもの

- `Assets/Scripts/OazukeDog.Runtime.asmdef`
- スワイプ入力とPointer入力を扱う `InputManager`
- 方向判定を担当する `SwipeGestureDetector`
- 4画面状態を管理する `ScreenManager`
- 画面遷移表を持つ `ScreenTransitionTable`
- ノッチ等に対応する `SafeAreaFitter`
- Scene一括構築用の `Assets/Editor/MainScenePhase1Setup.cs`
- EditModeテスト
- Build SettingsのScene参照を `MainScene` へ更新
- 1080 x 1920基準、Portrait固定、Safe Area対応
- MainSceneへPhase 1のCanvas・4Panel・Manager構成を生成

### Unity Editorで必要な操作

1. Unityでプロジェクトを開き、Consoleにコンパイルエラーがないことを確認する。
2. Hierarchyに `Phase1Root` が作成済みであることを確認する。
3. `Ctrl+S` でSceneを保存する。

構成を再生成する場合のみ `OazukeDog > Setup Phase 1 Scene` を実行する。  
セットアップは再実行可能で、既存の `Phase1Root` だけを作り直す。
`Main Camera` と `Global Light 2D` は維持される。

### Inspector設定

`Oazuke Dog > Setup Phase 1 Scene` 実行後に以下が自動設定される。

#### Canvas

- Render Mode: `Screen Space - Overlay`
- UI Scale Mode: `Scale With Screen Size`
- Reference Resolution: `1080 x 1920`
- Match: `0.5`

#### Managers

- `InputManager`
  - Minimum Swipe Screen Ratio: `0.08`
  - Maximum Swipe Duration: `0.8`
- `ScreenManager`
  - 4画面Panelへの参照
  - クレジット・遊び方Overlayへの参照
  - InputManagerへの参照

#### SafeAreaRoot

- `SafeAreaFitter`
- 実行時の `Screen.safeArea` に合わせてアンカーを更新

#### Player Settings

- Default Orientation: `Portrait`
- Portrait Upside Down: 無効
- Landscape Left / Right: 無効

### Animator / Input System / Asset設定

- Input Systemのみを使用する。
- 既存のInput Action Asset変更は不要。
- Phase 1では画像・Animator・音声アセットは不要。
- `EventSystem` と `InputSystemUIInputModule` を自動作成する。

### 確認手順

1. `MainScene` を開いてPlay Modeへ入る。
2. タイトル画面が表示されることを確認する。
3. 上へスワイプするとキャラクター選択画面へ遷移する。
4. キャラクター選択画面で上へスワイプするとゲーム仮画面へ遷移する。
5. タイトルで右へスワイプするとスタッフクレジットを表示する。
6. オーバーレイ表示中に左右どちらかへスワイプすると閉じる。
7. タイトルで左へスワイプすると遊び方を表示する。
8. Game Viewを複数の縦画面比率へ変更して、背景と文字がSafe Area内に収まることを確認する。

### Test Runner

1. `Window > General > Test Runner` を開く。
2. `EditMode` を選択する。
3. `Run All` を実行する。
4. スワイプ方向、しきい値、最大時間、画面遷移のテストが成功することを確認する。

隔離した検証用プロジェクトでScene生成とC#コンパイルを実行済み。  
EditModeテストは14件中14件成功。

リザルトへの遷移はPhase 1ではゲームロジック未実装のため、将来Phase 6のゲームオーバーから接続する。

