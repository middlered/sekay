// Sekai.MaterialExchangeHeaderCeilItem
namespace Sekai;

class MaterialExchangeHeaderCeilItem
{
    public MaterialExchangeHeaderCeilItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnErrorLoadAtlas(bool setNativeSize)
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

    B2:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        AtlasImage.set_SpriteName(/* … */);
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B47;
        CallIndirect(x9);

    B10:
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B53;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B16:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Object.name;
        goto B23;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B20:
        return;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B22:

    B23:
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        if (w9 == 0) goto B48;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        // cmp w9, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        // cmp w9, #4
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B37:
        if (w8 == 0) goto B45;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        TailCall(CP.LogUtility.LogError);

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void OnSuccessLoadAtlas(bool setNativeSize)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (w20 == 0) goto B7;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(MaterialExchangeHeaderCeilItem.ViewData data, bool setNativeSize = false)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomImage.SetActive(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        UI.UIAtlasImageLoader.Load(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

}
