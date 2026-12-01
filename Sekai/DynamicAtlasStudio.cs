// Sekai.DynamicAtlasStudio
namespace Sekai;

class DynamicAtlasStudio
{
    public DynamicAtlasStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddRangeRenderInfo(List<DynamicAtlasStudio.RendererInfo> info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B4:
        UnresolvedCall();
    }

    public void AddRenderInfo(DynamicAtlasStudio.RendererInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public int AddTarget(GameObject obj, Vector3 minWorldPoint, Vector3 maxWorldPoint, Vector3 centerWorldPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        DynamicAtlasStudio.CreateRendererInfo(/* … */);
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.LE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B7;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void ClearRendererInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;
    }

    public static DynamicAtlasStudio.RendererInfo CreateRendererInfo(ref List<DynamicAtlasStudio.RendererInfo> referenceeRendererInfo, Camera renderCamera, Transform contentRoot, GameObject obj, Vector3 minWorldPoint, Vector3 maxWorldPoint, Vector3 centerWorldPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:

    B12:
        if (x20 == 0) goto B10;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        DynamicAtlasStudio.TryGetEmptySpaceUV(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B16:
        if (w8 == 0) goto B29;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.Camera.ViewportToWorldPoint(/* … */);
        if (x19 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_position(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    public DynamicAtlasStudio.RendererInfo GetRenderInfoIndexOf(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w8, w1
        if (ArmCondition.LE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void GetRendererInfo(out List<DynamicAtlasStudio.RendererInfo> rendererInfo)
    {
        TailCall(Unresolved);
    }

    public void Release()
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        _ = UnityEngine.Camera.targetTexture;
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B3:
        UnresolvedCall();
    }

    public void RemoveInfo(DynamicAtlasStudio.RendererInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B7;
        // cmp w8, w1
        if (ArmCondition.LE) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private static int SafeGetInvalidIndex(ref List<DynamicAtlasStudio.RendererInfo> referenceRendererInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:

    B9:
        return Result();
    }

    public void Setup(Vector2Int renderTargetSize, float cameraSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Camera.set_orthographicSize(/* … */);
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        if (x21 == 0) goto B5;
        UnityEngine.Camera.set_targetTexture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public static bool TryGetEmptySpaceUV(ref List<DynamicAtlasStudio.RendererInfo> referenceInfo, Vector2 objUVSize, out Vector2 uv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        // fcmp s0, s1
        if (x8 == 0) goto B75;
        // cmp w8, #1

    B87:

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x0 == 0) goto B75;
        goto B91;

    B90:
        if (x0 == 0) goto B75;

    B91:
        if ((w19 & (1UL << 0)) == 0) goto B114;
        // cmp w23, w8
        if (ArmCondition.GE) goto B114;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();

    B94:
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 == 0) goto B100;
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 == 0) goto B101;
        goto B43;

    B100:
        UnresolvedCall();
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        // fcmp s1, s0
        // fcmp s11, s0
        if ((w8 & (1UL << 0)) == 0) goto B109;
        if (w9 == 0) goto B110;

    B105:
        // cmp w28, #0
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B106:
        if (w8 == 0) goto B111;

    B107:
        // cmp w28, w8
        if (ArmCondition.GE) goto B112;

    B108:
        // cmp w9, #0
        // cmp w9, w8
        goto B113;

    B109:
        UnresolvedCall();
        if (w9 != 0) goto B105;

    B110:
        UnresolvedCall();
        // cmp w28, #0
        if ((w8 & (1UL << 0)) != 0) goto B106;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B107;

    B111:
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B108;

    B112:

    B113:
        if (x0 != 0) goto B91;
        goto B75;

    B114:
        if ((w19 & (1UL << 0)) != 0) goto B61;
        // cmp w23, #0xfa
        if (ArmCondition.LT) goto B16;
        // cmp w26, #0xf9
        if (ArmCondition.LE) goto B87;
        goto B120;

    B61:
        // cmp w23, #0xfa
        if (ArmCondition.GE) goto B63;
        // cmp w8, #0xfa
        if (ArmCondition.LT) goto B120;

    B63:
        // cmp w8, #0xfa
        if (ArmCondition.LE) goto B116;
        // cmp w8, #0xfa
        if (ArmCondition.GT) goto B120;

    B116:
        // cmp w23, #0xfb
        // cmp w9, #0xfb
        if (ArmCondition.LT) goto B87;
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:
        goto B120;

    B119:

    B120:
        if ((w8 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();

    B121:
        return Result();

    B75:
        UnresolvedCall();
    }

    public Transform get_ContentRoot()
    {
        return Result();
    }

    public Camera get_RenderCamera()
    {
        return Result();
    }

    public int get_RenderLayerId()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_layer);

    B3:
        UnresolvedCall();
    }

    public RenderTexture get_TargetTexture()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Camera.get_targetTexture);

    B5:
        UnresolvedCall();
    }

}
