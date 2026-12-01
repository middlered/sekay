// Sekai.SpineModelCharacter
namespace Sekai;

class SpineModelCharacter
{
    public SpineModelCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Spine.Unity.SkeletonAnimation..ctor);
    }

    public override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Spine.Unity.SkeletonRenderer.Awake(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void BuildFromCharacterCacheData(CharacterCacheData charaAsset, bool isCacheStream = false)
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

    B2:
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B7:
        if (w8 == 0) goto B33;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B18:
        // cmp w21, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AttachTexture(/* … */);
        if (x0 != 0) goto B18;
        goto B28;

    B21:
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B24:
        // cmp w21, w8
        if (ArmCondition.GE) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AddAnimationData(/* … */);
        if (x0 != 0) goto B24;

    B28:
        UnresolvedCall();

    B40:
        SpineModel.BuildFinalize(/* … */);
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public void BuildTextureFromCharacterCacheData(CharacterCacheData boneCharaAsset, Vector2 scaleRatio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.ReplaceTexture(/* … */);
        if (x0 != 0) goto B6;
        goto B16;

    B9:
        if (x0 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B12:
        // cmp w21, w8
        if (ArmCondition.GE) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AddAnimationData(/* … */);
        if (x0 != 0) goto B12;

    B16:
        UnresolvedCall();

    B22:
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        Spine.Unity.SkeletonExtensions.SetColor(/* … */);

    B24:
        SpineModel.set_SortingOrder(/* … */);
        SpineModel.set_SortingLayerName(/* … */);
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_localScale(/* … */);
        return;
    }

    protected override void Start()
    {
        return;
    }

}
