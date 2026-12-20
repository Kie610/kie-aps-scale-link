using UnityEngine;
using VRC.SDKBase;

namespace Kie.ApsScaleLink
{
    /// <summary>
    /// AvatarPoseSystem (APS) が切り離した Humanoid ボーンの Scale アニメーションを、APS の Driver へ付け替えて
    /// 子ボーン (目・Head・LowerLeg など) へ伝わるようにする。アバターのどこかに 1 つ置く。
    /// 素体プレハブに置けば派生アバターへ継承される。
    /// </summary>
    [AddComponentMenu("Kie/kieApsScaleLink")]
    [DisallowMultipleComponent]
    public class ApsScaleLinkSettings : MonoBehaviour, IEditorOnly
    {
        [Tooltip("APS ビルド後に、Humanoid ボーンの Scale アニメーションを子ボーンへ伝えます。")]
        public bool linkEnabled = true;
    }
}
