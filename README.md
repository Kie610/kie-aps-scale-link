# kieApsScaleLink

AvatarPoseSystem (APS) 6.x を入れたアバターで、FX などから `Head`・`Neck`・脚・腕といった Humanoid ボーンの `Scale` を切り替えても、子ボーン（目・頭・すね・足など）が付いてこない問題を直す NDMF プラグインです。APS 本体には手を加えません。

典型的な症状は、頭を小さくするトグルを使うと、目を閉じたときに黒目がまぶたを突き抜けることです。

## インストール

1. ALCOM または VCC に、リポジトリ `https://kie610.github.io/vpm-listing/index.json` を追加します。
2. プロジェクトに `kieApsScaleLink` を追加します。

APS 本体は同梱していません。

## 使い方

アバターのどこかに `ApsScaleLinkSettings`（`Add Component > Kie > kieApsScaleLink`）を 1 つ置きます。素体のプレハブに置けば、派生アバターへも引き継がれます。設定項目は `linkEnabled`（有効・無効）だけです。

`Neck` と `Head` の両方を縮めているトグルは、`Neck` だけを縮める設定に直してください。両方残すと、縮小が二重に掛かります。

ビルドすると、Console に付け替えたボーンの数が出ます。

## 仕組み

APS 6.x は、Humanoid ボーンごとに Driver というオブジェクトを作り、Driver どうしを元の骨格と同じ形の親子に並べ替えます。元のボーンは、それぞれの Driver の直下へ移されます。このため、元の `Head` の `Scale` を動かしても、目の Driver は `Head` の子ではないので付いてきません。

このプラグインは APS の処理が終わった後で、APS が移した元ボーンの `m_LocalScale` のアニメーションを、そのボーンの Driver へ付け替えます。Driver の配下は元の骨格と同じ形の親子なので、APS を使わないときと同じように子ボーンへ伝わります。

- Constraint は追加しません。APS が作った Constraint（目線のハンドルを含む）にも触れません。
- `Scale` をアニメーションしていないボーンには何もしません。
- `Neck` だけを 0.92 にすれば、頭と目も 0.92 になります（APS を使わないときと同じ）。`Neck` と `Head` の両方を 0.92 にすると、頭は 0.92 × 0.92 = 0.8464 になります。

## 制約

- 対象は APS 6.x です（6.2.0 で確認）。4.3.x は骨格の組み方が違うため、効果はありません。
- 元ボーンが Driver の原点にない場合は、付け替えを見送って警告を出します。
- Driver の `Scale` を既にアニメーションしている場合（APS 自身を含む）は、上書きを避けるために付け替えを見送ります。
- VRChat の実機での見た目は、まだ確認していません（Unity 上の Av3Emulator で確認）。

## 動作環境

- VRChat SDK Avatars 3.7.0 以上、NDMF 1.14.0 以上
- AvatarPoseSystem 6.2.0 で確認

## ライセンス

MIT
