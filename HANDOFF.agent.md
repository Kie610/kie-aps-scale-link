# Agent handoff v1

updated: 2026-12-21
repo: D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-aps-scale-link (origin = github.com/Kie610/kie-aps-scale-link)
work_branch: main
upstream: origin/main
base: main
goal: APS 6.x が切り離した Humanoid ボーンの Scale アニメーションを、子ボーン（目・頭・すねなど）へ伝える

## State

complete:
- C: 0.1.0 の実装。APS が切り離した元ボーンの `m_LocalScale` カーブを、そのボーンの Driver へ付け替える。Constraint は追加しない

verified:
- C: 2026-12-21 — evidence: status=PASS; kind=runtime; command=Unity.exe -batchmode -projectPath avatar-dev -executeMethod ApsScaleLinkProbe.Run (-quit なし); environment=Unity 2022.3.22f1, APS 6.2.0, Milfy Variant の複製; scope=ビルド結果の Scale と位置 (Neck+Head・Head のみ・Neck のみ・対照 2 種); counts=passed=32, failed=0, skipped=0, not-run=0
- C: 2026-12-21 — evidence: status=PASS; kind=runtime; command=同上の Play 部 (Av3Emulator Non Local Clone); environment=同上; scope=Neck 0.92↔1.0 と左脚 1.0↔0.8 の同時操作、遷移中と停止後; counts=passed=20, failed=0, skipped=0, not-run=0
- C: 2026-12-21 — evidence: status=PASS; kind=runtime; command=ApsScaleLinkProbe.RunWithGate; environment=同上, kieApsGate 1.1.0 併用; scope=上の 2 項目と同じ; counts=passed=52, failed=0, skipped=0, not-run=0

not-run:
- U: U1 VRChat 実機での見た目（目を閉じたときの瞳、一人称表示、APS の体固定中）と、利用者の実アバターでのビルドは未確認

## Decisions

- C: 2026-12-18 — Driver への Constraint 追加をやめ、カーブの付け替えにした。APS 後の `GetBoneTransform` とカーブの対象が一致せず、対象が 0 件になったため
- C: 2026-12-18 — 利用者判断。頭サイズのトグルは `Neck` だけを縮める設定にする（トグルの編集は利用者が行う）

## Next

- 利用者のアバターへ導入し、VRChat で目を閉じたときの瞳と頭の大きさを確かめる — blocked-by: U1

## Paths

- C: `Editor/ApsScaleLinkPlugin.cs` — 付け替えの実装
- C: `Runtime/ApsScaleLinkSettings.cs` — 利用者が置くコンポーネント
- C: `../../avatar-dev/Assets/kieApsScaleLinkDebug/` — 検証用プローブ（配布物に含めない）

## Resume protocol

1. `AGENTS.md`、`README.md`、この文書を読む。
2. `git status -sb` と HEAD・upstream を確認する。
3. 実装を変えたら `ApsScaleLinkProbe` の `Run` と `RunWithGate` を実行し、結果を verified へ記録する。
4. push・公開・Release は、利用者の明示的な許可がある場合だけ行う。
