// Sekai.SpineModelCharacter
namespace Sekai;

class SpineModelCharacter
{
    public SpineModelCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.SpineModel..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.SpineModel..ctor);
    }

    public override void Awake()
    {
        TailCall(Sekai.SpineModel.Awake);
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
        if (x20 == 0) goto B35;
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
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B18:
        // cmp w21, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AttachTexture(/* … */);
        if (x0 != 0) goto B18;
        goto B35;

    B21:
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B24:
        // cmp w21, w8
        if (ArmCondition.GE) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AddAnimationData(/* … */);
        if (x0 != 0) goto B24;
        goto B35;

    B27:
        SpineModel.BuildFinalize(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x19 == 0) goto B35;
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

    B35:
        UnresolvedCall();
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
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.ReplaceTexture(/* … */);
        if (x0 != 0) goto B6;
        goto B19;

    B9:
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        SpineModel.AddAnimationData(/* … */);
        if (x0 != 0) goto B12;
        goto B19;

    B15:
        CallIndirect(x9);
        SpineModel.UpdateProperty(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    protected override void Start()
    {
        TailCall(Sekai.SpineModel.Start);
    }

}
