# Changelog

## 0.1.0 - 2026-12-21

- 初回作成。APS 6.x が切り離した Humanoid ボーンの `m_LocalScale` アニメーションを、NDMF の Transforming（APS の後、Avatar Optimizer の前）で、そのボーンの APS Driver へ付け替える。
- 設定コンポーネント `ApsScaleLinkSettings`（`IEditorOnly`、項目は `linkEnabled` のみ）。
