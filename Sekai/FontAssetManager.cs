// Sekai.FontAssetManager
namespace Sekai;

class FontAssetManager
{
    public FontAssetManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private void ClearFallbackFontAsset(TMP_FontAsset fontAsset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailJumpIndirect(x2);
    }

    public override void OnFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SingletonMonoBehaviour<object>.OnFinalize(/* … */);
        FontAssetManager.UnloadDynamicFontAsset(/* … */);
        FontAssetManager.UnloadBaseFontAsset(/* … */);
        TailCall(Sekai.FontAssetManager.UnloadOnDemandFontAsset);
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SingletonMonoBehaviour<object>.OnInitialize(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B19;
        if (x25 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B19;
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public void SetupBuiltinFontAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B27;
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B27;
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
    }

    public void SetupOnDemandFontAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x25 == 0) goto B33;
        if (x26 == 0) goto B33;
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B14:

    B15:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x24 == 0) goto B33;
        if (x23 == 0) goto B33;
        UnresolvedCall();
        if (w0 == 0) goto B27;
        // cmp w2, #1
        if (ArmCondition.LT) goto B28;
        System.Array.Clear(/* … */);
        goto B28;

    B27:

    B28:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallIndirect(x9);
        TailCall(Sekai.FontAssetManager.UnloadBuiltInFontAsset);

    B33:
        UnresolvedCall();
    }

    private void UnloadBaseFontAsset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        TailCall(UnityEngine.Resources.UnloadAsset);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;
    }

    private void UnloadBuiltInFontAsset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        TailCall(UnityEngine.Resources.UnloadAsset);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;
    }

    private void UnloadDynamicFontAsset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TMPro.TMP_FontAsset.ClearFontAssetData(/* … */);
        TailCall(UnityEngine.Resources.UnloadAsset);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        TMPro.TMP_FontAsset.ClearFontAssetData(/* … */);
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UnloadOnDemandFontAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        // cmp w20, #1
        if (ArmCondition.MI) goto B15;
        goto B6;

    B5:
        // cmp w20, #0
        if (ArmCondition.LE) goto B14;

    B6:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B5;

    B14:
        if (x21 == 0) goto B20;

    B15:
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);

    B18:
        return;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

}
