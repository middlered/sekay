// Sekai.SupportDeckBonusView
namespace Sekai;

class SupportDeckBonusView
{
    public SupportDeckBonusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static bool ApplyIconTexture(UITextureLoader loader, AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UI.UITextureLoader.RawImage;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        goto B15;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B16;
        if (x20 == 0) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B10:
        if (x19 == 0) goto B16;
        goto B14;

    B12:
        UnityEngine.Sprites.DataUtility.GetOuterUV(/* … */);
        _ = UnityEngine.Sprite.texture;
        if (x19 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B14:
        UnityEngine.UI.RawImage.set_uvRect(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void Setup(SupportDeckBonusView.ViewData viewData)
    {
        // Generated implementations: 2, 16 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if (x8 == 0) goto B54;

    B50:
        if (x8 == 0) goto B55;

    B51:
        if (x0 != 0) goto B56;
        goto B32;

    B53:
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
        if (x8 != 0) goto B50;

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B51;

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B56:
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x19 == 0) goto B32;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B9:
        if (w8 == 0) goto B31;

    B38:
        System.Decimal.Truncate(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B32;
        CallIndirect(x9);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B32;
        goto B45;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;

    B45:
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B31:
        UnresolvedCall();
        goto B38;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

}
