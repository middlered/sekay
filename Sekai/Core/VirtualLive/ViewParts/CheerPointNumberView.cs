// Sekai.Core.VirtualLive.ViewParts.CheerPointNumberView
namespace Sekai.Core.VirtualLive.ViewParts;

class CheerPointNumberView
{
    public CheerPointNumberView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        // cmp w9, #0xa
        if (ArmCondition.EQ) goto B12;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B6:
        if (w8 == 0) goto B36;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B38;

    B12:

    B13:
        // cmp x21, x8
        if (ArmCondition.GE) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B38;
        _ = System.String.Chars;
        if (x8 == 0) goto B38;
        // cmp x21, x9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B38;
        // cmp x21, x9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 != 0) goto B13;
        goto B38;

    B23:
        Core.VirtualLive.ViewParts.CheerPointNumberView.SetNumberImage(/* … */);
        if (x20 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B26:
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B26;

    B28:
        if (x20 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B31:
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B31;

    B33:
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void SetNumberColor(Color color)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetNumberImage(int number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        goto B6;

    B5:
        if (x8 == 0) goto B34;

    B6:
        // cmp x26, x9
        if (ArmCondition.GE) goto B30;
        // cmp x26, x21
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = System.String.Chars;
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B5;

    B23:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        // cmp x26, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B30:
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B34;
        // cmp w21, w9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private void SetOutlineColor(Color color)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public int get_Number()
    {
        return Result();
    }

    public Color get_OutlineColor()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void set_Number(int value)
    {
        TailCall(Sekai.Core.VirtualLive.ViewParts.CheerPointNumberView.SetNumberImage);
    }

    public void set_OutlineColor(Color value)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
