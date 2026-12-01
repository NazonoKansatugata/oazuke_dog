# プロジェクト文書

## 文書一覧

- [ゲーム仕様書](ゲーム仕様書.md)
- [実装計画](実装計画.md)
- [Unity Editor作業ログ](UnityEditor作業ログ.md)

## 運用方針

- 仕様変更は、まず「ゲーム仕様書」を更新する。
- 実装を進める前に「実装計画」の対象フェーズと完了条件を確認する。
- コードだけで完了しない設定やアセット操作は、実装ごとに「Unity Editor作業ログ」へ記録する。
- 数値調整や未決定項目は、決定値と仮値を区別して記載する。

## 今後の実装時に記録するUnity Editor操作

実装後に少なくとも以下を `UnityEditor作業ログ.md` へ記載する。

1. Scene・GameObjectの追加やHierarchy変更
2. コンポーネントの追加・Inspector参照設定
3. Canvas、Prefab、ScriptableObject、Animatorの設定
4. Input SystemやPlayer Settings、Build Settingsの変更
5. 画像・音声・フォントなどのImport設定
6. Animation EventやTransitionの設定
7. 動作確認に必要なPlay Mode手順

