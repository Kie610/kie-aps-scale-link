// AvatarPoseSystem (APS) 6.x は Humanoid ボーン X を、Driver の鎖 (X.Driver の子に子ボーンの Driver) の
// 直下へ移す。元の X は Driver の葉になり、子ボーンの Driver は X の兄弟になるので、
// FX などで X の Scale を動かしても子ボーン (目・Head・LowerLeg など) へ伝わらない。
//
// 本プラグインは APS の後段で、切り離された元ボーンの m_LocalScale カーブを、その Driver へ付け替える。
// Driver の配下は元の親子関係と同じ形の鎖なので、APS を使わないときと同じ伝わり方になる。
// Constraint は追加せず、APS が作ったものにも触れない。
using System.Collections.Generic;
using System.Linq;
using nadena.dev.ndmf;
using nadena.dev.ndmf.animator;
using UnityEditor;
using UnityEngine;

[assembly: ExportsPlugin(typeof(Kie.ApsScaleLink.ApsScaleLinkPlugin))]

namespace Kie.ApsScaleLink
{
    public class ApsScaleLinkPlugin : Plugin<ApsScaleLinkPlugin>
    {
        public override string QualifiedName => "com.kie.kie-aps-scale-link";
        public override string DisplayName => "kieApsScaleLink";

        private const string ApsPlugin = "ZeroFactory.AvatarPoseSystem.NDMF";

        // APS が動く前の Humanoid ボーンと、その親
        private class State
        {
            public readonly Dictionary<Transform, Transform> OriginalParents = new Dictionary<Transform, Transform>();
        }

        protected override void Configure()
        {
            InPhase(BuildPhase.Resolving)
                .BeforePlugin(ApsPlugin)
                .Run("Record humanoid bones before APS", ctx =>
                {
                    if (!IsEnabled(ctx)) return;
                    var animator = ctx.AvatarRootObject.GetComponent<Animator>();
                    if (animator == null || !animator.isHuman) return;
                    var state = ctx.GetState<State>();
                    for (var b = HumanBodyBones.Hips; b < HumanBodyBones.LastBone; b++)
                    {
                        var t = animator.GetBoneTransform(b);
                        if (t != null) state.OriginalParents[t] = t.parent;
                    }
                });

            InPhase(BuildPhase.Transforming)
                .AfterPlugin(ApsPlugin)
                .BeforePlugin("com.anatawa12.avatar-optimizer")
                .WithRequiredExtension(typeof(AnimatorServicesContext), seq =>
                    seq.Run("Move scale curves of APS-separated bones to their Drivers", Apply));
        }

        private static bool IsEnabled(BuildContext ctx)
        {
            var s = ctx.AvatarRootObject.GetComponentInChildren<ApsScaleLinkSettings>(true);
            return s != null && s.linkEnabled;
        }

        private static void Apply(BuildContext ctx)
        {
            if (!IsEnabled(ctx)) return;
            var asc = ctx.Extension<AnimatorServicesContext>();
            var index = asc.AnimationIndex;
            var paths = asc.ObjectPathRemapper;
            var moved = 0;

            foreach (var kv in ctx.GetState<State>().OriginalParents)
            {
                var bone = kv.Key;
                if (bone == null || bone.parent == null || bone.parent == kv.Value) continue; // APS が動かしていない
                var driver = bone.parent;

                var bonePath = paths.GetVirtualPathForObject(bone);
                var driverPath = paths.GetVirtualPathForObject(driver);
                var clips = index.GetClipsForObjectPath(bonePath)
                    .Where(c => c.GetFloatCurveBindings().Any(b => IsScale(b, bonePath)))
                    .ToList();
                if (clips.Count == 0) continue;

                // Driver を拡縮すると、元ボーンの Driver 内での位置も拡縮される。原点に無いと結果が変わる
                if (bone.localPosition.sqrMagnitude > 1e-8f)
                {
                    Debug.LogWarning($"[kieApsScaleLink] {bone.name} が Driver の原点に無いため、Scale の付け替えを見送りました (localPosition={bone.localPosition})。");
                    continue;
                }
                // shortcut: 不均一スケールで元ボーンと Driver の向きが違うと軸がずれる。実例が出たら回転を補正する
                // APS 自身などが Driver の Scale を動かしているなら、上書きになるので触らない
                if (index.GetClipsForObjectPath(driverPath).Any(c => c.GetFloatCurveBindings().Any(b => IsScale(b, driverPath))))
                {
                    Debug.LogWarning($"[kieApsScaleLink] {driver.name} の Driver に既に Scale のアニメーションがあるため、付け替えを見送りました。");
                    continue;
                }

                foreach (var clip in clips)
                foreach (var binding in clip.GetFloatCurveBindings().Where(b => IsScale(b, bonePath)).ToList())
                {
                    var curve = clip.GetFloatCurve(binding);
                    clip.SetFloatCurve(binding, null);
                    clip.SetFloatCurve(EditorCurveBinding.FloatCurve(driverPath, typeof(Transform), binding.propertyName), curve);
                }
                moved++;
            }

            Debug.Log($"[kieApsScaleLink] '{ctx.AvatarRootObject.name}' で {moved} 本のボーンの Scale を Driver へ付け替えました。");
        }

        private static bool IsScale(EditorCurveBinding b, string path) =>
            b.path == path && b.type == typeof(Transform) && b.propertyName.StartsWith("m_LocalScale.");
    }
}
