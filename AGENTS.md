# Agent instructions

kieApsScaleLink（`com.kie.kie-aps-scale-link`）のリポジトリ。**このフォルダのルートがそのまま VPM パッケージ**である。

## Scope and precedence

ユーザーの明示的な指示、この文書、既存コードの順に優先する。
ワークスペース全体の振り分け規則は `../../AGENTS.md` にある。

このリポジトリには実装だけが含まれる。**Unity 上での検証は `../../avatar-dev` で行う**（`file:` 参照で読まれている）。

## Project contract

- コンポーネント `ApsScaleLinkSettings`（`Runtime/ApsScaleLinkSettings.cs`）とそのフィールド名（`linkEnabled`）
- ビルド後の挙動（APS 6.x が切り離した元ボーンの `m_LocalScale` アニメーションを、そのボーンの APS Driver へ付け替える。Constraint は追加しない）
- パッケージ ID `com.kie.kie-aps-scale-link`

## Invariants

- **APS 本体には手を加えない。** 後段の NDMF パスでアニメーションの対象を付け替えるだけにし、APS の生成物（Constraint を含む）は変更しない。
- `ApsScaleLinkSettings` が置かれていないアバターには何もしない。
- Scale をアニメーションしていないボーンには何もしない。Constraint は追加しない。
- 明示的な権限なしに push、Release 作成、公開、remote 変更を行わない。

## Commands

Unity の検証は `../../avatar-dev` を開いて行う（APS の実物が必要なため）。

検証は `../../avatar-dev` の `ApsScaleLinkProbe`（`Assets/kieApsScaleLinkDebug/`）で行う。Play モードを使うので `-quit` を付けない。

```
"C:\Program Files\Unity\Hub\Editor\2022.3.22f1\Editor\Unity.exe" -batchmode -projectPath "D:\GitHub_WorkSpace\VRC\avatar-dev" -executeMethod ApsScaleLinkProbe.Run -logFile <ログ>
```

結果は `avatar-dev/Assets/kieApsScaleLinkDebug/_probe.txt` に書かれる。
