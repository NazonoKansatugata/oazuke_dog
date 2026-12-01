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

## 2026-12-01: Phase 2 キャラクター選択

### 自動で作成・変更されたもの

- `Assets/Scripts/Characters/CharacterDefinition.cs`
- `Assets/Scripts/Characters/CharacterSelectionModel.cs`
- `Assets/Scripts/Characters/CharacterSelectController.cs`
- 仮キャラクター3体のScriptableObject
  - まめ
  - くろ
  - しろ
- キャラクター選択画面の仮ビジュアルと名前表示
- ゲーム画面の選択キャラクター表示
- 回転風切替アニメーション
- Phase 2用EditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. Hierarchyの `Phase1Root > Managers` に `CharacterSelectController` があることを確認する。
4. 必要に応じて再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行する。
5. 再生成後はSceneを保存する。

現在のSceneにはPhase 2構成が反映済みのため、通常はメニュー実行不要。

### Inspector設定

自動設定済み。

#### CharacterSelectController

- Input Manager
- Screen Manager
- Characters: 3件
- Selection Visual
- Selection Name
- Game Visual
- Game Character Name
- Switch Duration: `0.22`

#### CharacterDefinition

以下の3ファイルを作成済み。

- `Assets/ScriptableObjects/Characters/mame.asset`
- `Assets/ScriptableObjects/Characters/kuro.asset`
- `Assets/ScriptableObjects/Characters/shiro.asset`

キャラクター画像を追加する場合は、今後 `CharacterDefinition` にPrefabまたはSprite参照を追加し、Inspectorへ設定する。

### Animator / Input System / Asset設定

- Phase 2の切替演出はAnimatorではなく、`Time.unscaledDeltaTime` を使うコードTween。
- 追加のInput Action作成は不要。
- 仮画像はUI `Image` の色を使う。
- 将来のキャラクター画像へ差し替える際は、`CharacterVisual` と `SelectedCharacterVisual` を含む表示設定を確認する。

### 確認手順

1. MainSceneをPlay Modeで開く。
2. タイトルで上へスワイプしてキャラクター選択画面へ進む。
3. 右へスワイプすると左側のキャラクターへ循環する。
4. 左へスワイプすると右側のキャラクターへ循環する。
5. 切替時に表示が横方向へ縮み、入れ替わった後に戻ることを確認する。
6. 切替中に追加スワイプしても多重切替されないことを確認する。
7. 上へスワイプしてゲーム画面へ進む。
8. 選択したキャラクターの色と名前がゲーム画面へ反映されることを確認する。

### 検証結果

- Unity 6でコンパイル成功
- Phase 2を含むScene生成成功
- EditModeテスト: 22件中22件成功

## 2026-12-01: Phase 3 おやつ操作

### 自動で作成・変更されたもの

- `Assets/Scripts/Gameplay/SnackMotionModel.cs`
- `Assets/Scripts/Gameplay/SnackReleaseOutcome.cs`
- `Assets/Scripts/Gameplay/SnackController.cs`
- ゲーム画面のSnackTrack
- Home/Mouthマーカー
- おやつの仮Image
- 距離・状態表示テキスト
- 成功、落下、距離100到達処理
- おやつ操作のEditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. Hierarchyの `Phase1Root > Managers` に `SnackController` があることを確認する。
4. ゲームPanel内に以下があることを確認する。
   - `SnackTrack`
   - `HomeMarker`
   - `MouthMarker`
   - `Snack`
   - `DistanceText`
   - `SnackStatus`
5. 再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行してSceneを保存する。

通常はSceneへ反映済みのため、メニュー実行不要。

### Inspector設定

自動設定済み。

#### SnackController

- Input Manager
- Screen Manager
- Snack Rect
- Track Rect
- Home Marker
- Mouth Marker
- Distance Text
- Status Text
- Release Success Tolerance: `1`
- Drop Duration: `0.45`
- Drop Distance: `500`

#### Snack

- 仮サイズ: `160 x 160`
- 初期位置: Home Marker
- X座標は固定
- Y座標だけPointerに追従

### Animator / Input System / Asset設定

- Animator設定はまだ不要。
- 落下はコードで位置・回転を変更する仮演出。
- 食べられた時の犬の食事アニメーションはPhase 7で追加する。
- 現在の画像は仮Imageのため、将来は実素材へ差し替える。
- Input Actionの追加変更は不要。

### 確認手順

1. MainSceneをPlay Modeで開く。
2. タイトルからキャラクター選択を経てゲーム画面へ進む。
3. おやつ以外をタッチしても掴めないことを確認する。
4. おやつを掴んで左右へ指を動かしても、X座標が変わらないことを確認する。
5. 上下へドラッグするとHome/Mouth間だけ移動し、距離が0〜100になることを確認する。
6. 距離を上げた後、Home Markerまで戻して離すと成功になることを確認する。
7. 初期位置以外で離すと落下してリザルト画面へ進むことを確認する。
8. 距離100へ到達すると入力が終了し、失敗演出後にリザルトへ進むことを確認する。
9. リザルトで上へスワイプするとタイトルへ戻ることを確認する。

### 検証結果

- Unity 6でコンパイル成功
- Phase 3を含むScene生成成功
- EditModeテスト: 37件中37件成功

### 仕様補足

Phase 2で実装したキャラクター切替の縮小演出は意図した仕様と異なる。  
後で、全キャラクターが円周上に並び、横のキャラクターが中央へ回り込むカルーセル演出へ変更する。

## 2026-12-01: Phase 4 距離・難易度

### 自動で作成・変更されたもの

- `Assets/Scripts/Difficulty/DangerLevel.cs`
- `Assets/Scripts/Difficulty/DifficultyRules.cs`
- `Assets/Scripts/Difficulty/DifficultyConfig.cs`
- `Assets/Scripts/Difficulty/DifficultyManager.cs`
- `Assets/ScriptableObjects/Difficulty/DefaultDifficulty.asset`
- 危険度、噛みつき猶予、経過時間の表示
- 距離境界、時間倍率、最低猶予、追撃地点のEditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. Hierarchyの `Phase1Root > Managers` に `DifficultyManager` があることを確認する。
4. GamePanelに以下の表示があることを確認する。
   - `DangerText`
   - `DelayText`
   - `ElapsedText`
5. `Assets/ScriptableObjects/Difficulty/DefaultDifficulty.asset` を選択し、調整値を確認する。
6. 再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行してSceneを保存する。

### Inspector設定

自動設定済み。

#### DifficultyManager

- Screen Manager
- Snack Controller
- Difficulty Config
- Danger Text
- Delay Text
- Elapsed Text

#### DefaultDifficulty

- Base Delays: `1.5, 1.0, 0.7, 0.5`
- Elapsed Thresholds: `15, 30, 45, 60`
- Elapsed Multipliers: `1.0, 0.9, 0.8, 0.7, 0.6`
- Minimum Delay: `0.25`
- Follow-up Distance Step: `20`
- Follow-up Stop Distance: `20`

Inspectorの値を変更すると、コード変更なしで猶予時間と追撃地点を調整できる。

### Animator / Input System / Asset設定

- Animator設定はPhase 4では追加しない。
- 危険度に応じた犬の表情・攻撃演出はPhase 5で接続する。
- Input Systemの変更は不要。
- 経過時間と難易度表示はUI Textの仮表示。

### 確認手順

1. MainSceneをPlay Modeで開始する。
2. タイトルからゲーム画面へ進む。
3. 距離0では「安全地帯」「噛みつき: なし」と表示される。
4. おやつを距離21、41、61、81へ移動し、危険度が切り替わることを確認する。
5. 距離帯に応じて噛みつき猶予が `1.5 / 1.0 / 0.7 / 0.5` 秒へ変化することを確認する。
6. 15秒ごとに経過時間倍率が反映され、猶予時間が短くなることを確認する。
7. 猶予時間がMinimum Delay `0.25` 秒未満にならないことを確認する。
8. 距離100では口の中扱いになり、おやつ操作の失敗演出へ移る。
9. ゲーム終了後に再度ゲーム画面へ戻ると、経過時間が0へリセットされる。

### 検証結果

- Unity 6でコンパイル成功
- Phase 4を含むScene生成成功
- EditModeテスト: 72件中72件成功

## 2026-12-01: Phase 5 噛みつき・連続追撃

### 自動で作成・変更されたもの

- `Assets/Scripts/Characters/BiteState.cs`
- `Assets/Scripts/Characters/BiteAttackModel.cs`
- `Assets/Scripts/Characters/CharacterBiteController.cs`
- 犬の仮飛びつき・復帰演出
- 予備動作タイマー
- 口到達時の捕獲・回避判定
- 連続追撃
- 距離0・Round成功・ゲームオーバー時の攻撃リセット
- 攻撃状態表示
- 噛みつきモデルのEditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. Hierarchyの `Phase1Root > Managers` に `CharacterBiteController` があることを確認する。
4. GamePanelに `AttackText` があることを確認する。
5. 再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行してSceneを保存する。

通常はSceneへ反映済みのため、メニュー実行不要。

### Inspector設定

自動設定済み。

#### CharacterBiteController

- Screen Manager
- Snack Controller
- Difficulty Manager
- Character Visual: ゲーム画面の選択犬
- Attack Text
- Follow-up Chance: `0.45`
- Maximum Attack Stages: `4`
- Lunge Distance: `70`
- Recovery Duration: `0.20`

### Animator / Animation Event設定

現在はコードTweenによる飛びつきの仮演出。

実素材のAnimatorを作成した後、噛みつきAnimationの犬の口がおやつへ到達するフレームにAnimation Eventを追加し、以下を指定する。

```text
Function: OnBiteImpact
Object: CharacterBiteController付きGameObject
```

Animation Event導入時は、同じ到達タイミングで `LungeRoutine` の自動判定も無効化する。  
詳細はアニメーション制作時に調整する。

### 確認手順

1. MainSceneをPlay Modeで開始する。
2. タイトルからゲーム画面へ進む。
3. おやつを距離21以上へ動かす。
4. `AttackText` に発見・興味・食べたい・限界のリアクション時間が表示される。
5. リアクション終了後に犬が飛びつき、捕獲境界が開始距離-5になることを確認する。
6. 噛みつきモーション時間が難易度の猶予値になることを確認する。
7. 捕獲境界より手前へ引っ込めると「攻撃回避」になることを確認する。
8. 回避後、ランダムで次の攻撃地点が20手前になることを確認する。
9. 距離80から開始した場合、最大で `80 → 60 → 40 → 20` の追撃になることを確認する。
10. 口到達時におやつが捕獲境界以上なら食べられてリザルトへ遷移する。
11. おやつを距離0へ戻して離すと成功になり、攻撃段階がリセットされる。
12. 途中離し・距離100・犬の捕獲後にリザルトへ進むことを確認する。

### 検証結果

- Unity 6でコンパイル成功
- Phase 5を含むScene生成成功
- EditModeテスト: 86件中86件成功

### 調整メモ

- 追撃確率は仮値 `0.45`
- 最大攻撃段階は仮値 `4`
- 飛びつき表示と実際の素材アニメーションは今後同期調整する
- Animation Event導入後もランダム追撃・攻撃段階管理は本実装を再利用する
- 難易度値は噛みつき開始前の待ち時間ではなく、噛みつきモーション所要時間
- リアクション段階と開始前待ち時間は別調整値 `reactionDelays`

## 2026-12-01: Phase 6 ゲームサイクル・スコア・リザルト

### 自動で作成・変更されたもの

- `Assets/Scripts/Gameplay/ScoreRunModel.cs`
- `Assets/Scripts/Gameplay/ScoreService.cs`
- `Assets/Scripts/Save/SaveManager.cs`
- `Assets/Scripts/Result/ResultController.cs`
- `Assets/Scripts/Result/ShareUrlBuilder.cs`
- ゲーム画面の現在スコア表示
- リザルトの最終スコア、ハイスコア、NEW RECORD表示
- X共有ボタン
- Phase 6のEditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. `Phase1Root > Managers` に以下があることを確認する。
   - `SaveManager`
   - `ScoreService`
   - `ResultController`
4. ResultPanelに共有ボタンと各スコア表示があることを確認する。
5. 再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行してSceneを保存する。

### Inspector設定

#### ScoreService

- Screen Manager
- Snack Controller
- Save Manager
- Score Text

#### ResultController

- Screen Manager
- Score Service
- Final Score Text
- High Score Text
- New Record Text
- Share Button
- Game URL: 初期値は空欄

公開URLが決まったらResultControllerの`Game URL`へ設定する。

#### DefaultDifficulty

- Reaction Delays: `0.8 / 0.65 / 0.45 / 0.25`
- 危険度の注意・危険・非常に危険・絶体絶命に対応する仮値

### Animator / Input System / Asset設定

- Phase 6では追加のAnimator設定は不要。
- 共有は`Application.OpenURL`でX投稿画面を開く。
- Input Actionの追加変更は不要。
- PlayerPrefsキー
  - `oazuke_dog.high_score`
  - `oazuke_dog.selected_character`

### 確認手順

1. MainSceneをPlay Modeで開始する。
2. ゲーム画面へ進み、おやつを距離0へ戻して離して成功させる。
3. スコアが1増えることを確認する。
4. 途中でおやつを離す、または噛みつかれる。
5. 演出終了後、リザルトで最終スコアとハイスコアが表示される。
6. 既存ハイスコアを超えた場合だけNEW RECORDが表示される。
7. Play Modeを終了して再度開始し、ハイスコアが保持されることを確認する。
8. X共有ボタンを押し、ブラウザの投稿画面が開くことを確認する。
9. 投稿文に最終スコアが含まれることを確認する。
10. 上へスワイプするとタイトルへ戻る。
11. 再度ゲーム画面へ入るとRunスコアが0へ戻る。

### 検証結果

- Unity 6でコンパイル成功
- Phase 6を含むScene生成成功
- EditModeテスト: 95件中95件成功

### 噛みつき仕様の訂正

- 猶予時間は噛みつきモーション開始までではなく、モーション開始から口到達までの時間。
- 捕獲境界は噛みつきモーション開始時のおやつ距離-5。
- 噛みつき前の「発見・興味・食べたい・限界」は別のリアクション時間で管理。
- 連続追撃は初段のモーション時間を使う。

## 2026-12-02: Phase 7 演出・素材とキャラクターカルーセル修正

### 自動で作成・変更されたもの

- `Assets/Scripts/Characters/CharacterCarouselLayout.cs`
- `Assets/Scripts/Characters/CharacterVisualPresenter.cs`
- `Assets/Scripts/Core/ScreenPresentationController.cs`
- CharacterDefinitionのPortrait / Animator Controller参照
- キャラクター選択を円周カルーセルへ変更
- 犬の危険度別色・スケール演出
- 回避・捕獲・落下時の犬反応
- おやつ掴み中のスケール演出
- 画面遷移フェード
- リザルト入場ポップ演出
- カルーセル配置のEditModeテスト

### Unity Editorで必要な操作

1. Unityでプロジェクトを開く。
2. `Assets/Scenes/MainScene.unity` を開く。
3. CharacterSelectPanelに以下の3表示があることを確認する。
   - `CharacterVisualMame`
   - `CharacterVisualKuro`
   - `CharacterVisualShiro`
4. `Phase1Root > Managers` に以下があることを確認する。
   - `CharacterVisualPresenter`
   - `ScreenPresentationController`
5. 各CharacterDefinitionで実立ち絵が完成したらPortraitへSpriteを設定する。
6. Animator Controllerが完成したらCharacterDefinitionのAnimator Controllerへ設定する。
7. 再生成する場合は `OazukeDog > Setup Phase 1 Scene` を実行してSceneを保存する。

### Inspector設定

#### CharacterSelectController

- Selection Visuals: 3体分
- Switch Duration: `0.42`
- Carousel Radius X: `330`
- Carousel Radius Y: `110`

#### CharacterVisualPresenter

- Difficulty Manager
- Character Select Controller
- Bite Controller
- Snack Controller
- Character Image
- Reaction Duration: `0.18`
- Shake Distance: `12`

#### ScreenPresentationController

- Title / CharacterSelect / Game / ResultのCanvasGroup
- Transition Duration: `0.24`

#### ResultController

- Result Content
- Entrance Duration: `0.32`

### Animator / 素材設定

現在の立ち絵は色付きImageの仮素材。CharacterDefinitionのPortraitへSpriteを設定すると、選択画面とゲーム画面へ反映する。

Animator Controllerを導入する場合:

1. キャラクターPrefabまたは表示ImageにAnimatorを追加する。
2. CharacterDefinitionのAnimator Controllerを各キャラクターへ設定する。
3. 実表示側で選択キャラクターに応じてAnimatorのRuntimeAnimatorControllerを差し替える。
4. 噛みつき口到達フレームへ`OnBiteImpact` Animation Eventを追加する。
5. コードTweenによる飛びつき距離移動とAnimator移動が二重にならないよう調整する。

最低アニメーション:

- Idle
- Notice
- Caution
- Danger
- BiteWindup
- BiteLunge
- Eat
- ReactToDrop
- Recover

最低音素材:

- 掴み
- 成功
- 噛みつき予兆
- 噛みつき成立
- 落下
- 画面遷移
- BGM

### 確認手順

1. MainSceneをPlay Modeで開始する。
2. タイトルからキャラクター選択へ進む。
3. 3体が中央・左右へ円周状に配置される。
4. 左右スワイプで全キャラクターが楕円上を同時に回る。
5. 選択キャラクターが中央・手前へ移動し、大きく表示される。
6. ゲーム開始後、選択色・Portraitがゲーム画面へ反映される。
7. おやつを掴むと一時的に拡大する。
8. 危険度上昇に合わせて犬の色とスケールが変化する。
9. 噛みつき回避・捕獲・落下時に反応演出が入る。
10. Panel遷移時にフェードと位置移動が入る。
11. リザルト表示時にスコア領域がポップ演出される。

### 検証結果

- Unity 6でコンパイル成功
- Phase 7を含むScene生成成功
- EditModeテスト: 99件中99件成功

### 修正予約の解消

Phase 2の縮小風切替は廃止した。  
現在は「全キャラクターが円周上に並び、隣のキャラクターが中央へ回り込む」仕様の実装となっている。

