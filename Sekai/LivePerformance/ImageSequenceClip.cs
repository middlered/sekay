// Sekai.LivePerformance.ImageSequenceClip
namespace Sekai.LivePerformance;

class ImageSequenceClip
{
    public ImageSequenceClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    private ImageSequenceClip.MeshInfo CreateMeshInfo(ImageSequenceClip.TargetMeshData.MeshType meshType, int decorationIndex, string path, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B5;
        if (w22 != 0) goto B7;
        System.String.Concat(/* … */);
        goto B6;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);

    B6:
        goto B8;

    B7:

    B8:
        LivePerformance.ImageSequenceClip.CreateMeshInfo(/* … */);
        return Result();
    }

    public ImageSequenceClip.MeshInfo CreateMeshInfo(string targetName, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B15:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B9:
        if (x20 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B14;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    private Transform GetStageParent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.GameObject.get_transform);

    B10:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        LivePerformance.ImageSequenceClip.MeshInfo.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        UnresolvedCall();

    B28:
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B16:
        return;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.DestroyImmediate(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetTexture(Texture2D texture)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Material.set_mainTexture);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LivePerformance.ImageSequenceClip.GetStageParent(/* … */);
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B6;

    B26:
        // cmp w10, w8
        if (ArmCondition.GE) goto B23;

    B6:
        if (x22 == 0) goto B24;
        if (x23 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w27, #1
        if (ArmCondition.EQ) goto B16;
        if (w27 != 0) goto B18;
        System.String.Concat(/* … */);
        LivePerformance.ImageSequenceClip.CreateMeshInfo(/* … */);
        if (x0 != 0) goto B19;
        goto B24;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        LivePerformance.ImageSequenceClip.CreateMeshInfo(/* … */);
        if (x0 != 0) goto B19;
        goto B24;

    B18:
        LivePerformance.ImageSequenceClip.CreateMeshInfo(/* … */);
        if (x0 == 0) goto B24;

    B19:
        if (x0 == 0) goto B24;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B10;
        goto B26;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
