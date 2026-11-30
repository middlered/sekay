// Sekai.Streaming.MotionStreamingMusicItemProp
namespace Sekai.Streaming;

class MotionStreamingMusicItemProp
{
    public MotionStreamingMusicItemProp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ApplyMaterialProperty(int id, Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B7;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B6:
        // cmp x23, x8
        if (ArmCondition.GE) goto B26;

    B7:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.Material.SetColor(/* … */);
        goto B11;

    B19:
        UnresolvedCall();
        goto B28;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ApplyMaterialProperty(int id, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B7;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B6:
        // cmp x23, x8
        if (ArmCondition.GE) goto B26;

    B7:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.Material.SetFloat(/* … */);
        goto B11;

    B19:
        UnresolvedCall();
        goto B28;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetTransportTypeFromMusicItemId(int musicItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void InitializeRenderers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.MotionStreamingMusicItemProp.ApplyMaterialProperty(/* … */);
        Streaming.MotionStreamingMusicItemProp.ApplyMaterialProperty(/* … */);
        TailCall(Sekai.Streaming.MotionStreamingMusicItemProp.ApplyMaterialProperty);
    }

    private void OnDisable()
    {
        return;
    }

    private void OnEnable()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.Streaming.MotionStreamingMusicItemProp.InitializeRenderers);

    B2:
        return;
    }

    public UniTask<Tween> PlaySpawnTweenAsync()
    {
        // Async MoveNext: 1652 bytes, 81 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.DOVirtual.Float x2
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x2
        // Async call: Sekai.Streaming.MotionStreamingMusicItemProp.ApplyMaterialProperty x1
        // Async call: Sekai.Streaming.MotionStreamingMusicItemProp.ResetTween x1
        // Async call: Sekai.Streaming.MotionStreamingMusicItemProp.SetVisible x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Tween PlayUnSpawnTween()
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Streaming.MotionStreamingMusicItemProp.ResetTween(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return Result();
    }

    public void ResetTween()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B6:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void SetPose(PoseData sample, PoseData nextSample, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x21 == 0) goto B49;
        if (x22 == 0) goto B11;
        if (x8 == 0) goto B50;
        if (x23 == 0) goto B49;
        if (x25 == 0) goto B50;
        _ = Streaming.PoseData.BoneCount;
        _ = Streaming.PoseData.BoneCount;
        // cmp w24, w0
        // cmp w9, w8
        // cmp w28, #1
        if (ArmCondition.LT) goto B48;
        // fcmp s8, s0
        // fcmp s8, #0.0
        goto B35;

    B11:
        if (x22 == 0) goto B50;
        _ = Streaming.PoseData.BoneCount;
        // cmp w8, w0
        // cmp w26, #1
        if (ArmCondition.LT) goto B48;
        goto B16;

    B14:
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.Transform.set_localRotation(/* … */);

    B15:
        // cmp x26, x22
        if (ArmCondition.EQ) goto B48;

    B16:
        if (x8 == 0) goto B50;
        // cmp x22, x9
        if (ArmCondition.HS) goto B51;
        if ((w25 & (1UL << 31)) != 0) goto B15;
        if (x8 == 0) goto B50;
        // cmp w25, w8
        if (ArmCondition.GE) goto B15;
        // cmp x22, x8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B15;
        if (x8 == 0) goto B50;
        // cmp w25, w9
        if (ArmCondition.HS) goto B51;
        if (x24 == 0) goto B50;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        // cmp w8, w25
        if (ArmCondition.NE) goto B15;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x25 == 0) goto B50;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.lossyScale;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B14;
        _ = UnityEngine.Transform.lossyScale;
        goto B14;

    B32:
        if (x27 == 0) goto B50;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Transform.SetPositionAndRotation(/* … */);

    B34:
        // cmp x28, x24
        if (ArmCondition.EQ) goto B48;

    B35:
        if (x8 == 0) goto B50;
        // cmp x24, x9
        if (ArmCondition.HS) goto B51;
        if ((w27 & (1UL << 31)) != 0) goto B34;
        if (x8 == 0) goto B50;
        // cmp w27, w9
        if (ArmCondition.GE) goto B34;
        // cmp x24, x9
        if (ArmCondition.GE) goto B34;
        // cmp x24, x9
        if (ArmCondition.GE) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B34;
        if (x26 == 0) goto B34;
        if (x23 == 0) goto B50;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        // cmp w8, w27
        if (ArmCondition.NE) goto B34;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B32;
        UnresolvedCall();
        goto B32;

    B48:

    B49:
        return;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    private void SetVisible(bool isVisible)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(int id = 0)
    {
        // Generated implementations: 2, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B10:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B12:
        if (w8 == 0) goto B32;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B29;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B19:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B64;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        Streaming.MotionStreamingMusicItemProp.GetTransportTypeFromMusicItemId(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B64;
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B62;

    B25:
        if (w8 == 0) goto B66;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        CP.LogUtility.LogError(/* … */);
        goto B61;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;

    B35:
        if (x20 == 0) goto B64;
        if (x8 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B53;
        goto B41;

    B40:
        if (x8 == 0) goto B64;

    B41:
        // cmp x25, x8
        if (ArmCondition.GE) goto B54;
        UnresolvedCall();
        CallConstructor<Streaming.MotionStreamingMusicItemProp.<>c__DisplayClass32_0>(/* … */);
        if (x8 == 0) goto B64;
        // cmp x25, x9
        if (ArmCondition.HS) goto B66;
        if (x23 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B64;
        // cmp x25, x9
        if (ArmCondition.HS) goto B66;
        if (x8 == 0) goto B64;
        // cmp x25, x9
        if (ArmCondition.HS) goto B66;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B40;
        if (x8 == 0) goto B64;
        // cmp x25, x9
        if (ArmCondition.HS) goto B66;
        goto B40;

    B53:
        // cmp w8, #1
        if (ArmCondition.GE) goto B70;

    B54:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;

    B57:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B64;
        UnityEngine.Renderer.GetSharedMaterials(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B57;

    B60:
        Streaming.MotionStreamingMusicItemProp.InitializeRenderers(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<Streaming.MotionStreamingMusicItemProp.<>c__DisplayClass32_0>(/* … */);
        if (x8 != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        if (w9 != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        if (x19 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    public SkinnedMeshRenderer get_BoneMesh()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public SkinnedMeshRenderer get_MeshRenderer()
    {
        return Result();
    }

    public MusicItemModel get_MusicItemModel()
    {
        return Result();
    }

    public int[] get_ValidBoneIndexies()
    {
        return Result();
    }

    private void set_BoneMesh(SkinnedMeshRenderer value)
    {
        TailCall(Unresolved);
    }

    private void set_Id(int value)
    {
        return;
    }

    private void set_MusicItemModel(MusicItemModel value)
    {
        TailCall(Unresolved);
    }

    private void set_ValidBoneIndexies(int[] value)
    {
        TailCall(Unresolved);
    }

}
