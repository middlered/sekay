// Sekai.UI.UIPartsCommonButton
namespace Sekai.UI;

class UIPartsCommonButton
{
    static UIPartsCommonButton()
    {
        // Generated implementations: 6, 888 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public UIPartsCommonButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsCommonButton.SetDisableCover(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B5:
        UI.UIPartsCommonButton.SetGlowCoverColor(/* … */);
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;
        goto B5;
    }

    public void Disable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Enable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private float GetFontSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private Vector2 GetSizeDelta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B10;
        // cmp w8, #3
        if (ArmCondition.HS) goto B10;
        goto B9;

    B7:
        // cmp w8, #2
        if (ArmCondition.HI) goto B10;

    B9:

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private string GetSpriteName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if (x0 == 0) goto B12;

    B9:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B12:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void RemoveAllAndAddListener(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void RemoveTapEffect()
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetBaseImage()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B4;
        UI.UIPartsCommonButton.GetSpriteName(/* … */);
        SpriteAtlasUtility.GetSprite(/* … */);
        TailCall(UnityEngine.UI.Image.set_sprite);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetCustomButtonActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetDefaultFontDB()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B5:
        UnresolvedCall();
    }

    public void SetDefaultFontEB()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontEB);

    B5:
        UnresolvedCall();
    }

    private void SetDisableCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if (x0 != 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B12:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B14;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetGlowCoverColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if (x0 != 0) goto B12;
        goto B21;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B12:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x20 == 0) goto B21;
        UI.CommonButtonTapEffect.Setup(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void SetImage(UIPartsCommonButton.DisplayTypeEnum displayTypeEnum)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x19 == 0) goto B4;
        UI.UIPartsCommonButton.GetSpriteName(/* … */);
        SpriteAtlasUtility.GetSprite(/* … */);
        UnityEngine.UI.Image.set_sprite(/* … */);

    B8:
        TailCall(Sekai.UI.UIPartsCommonButton.SetGlowCoverColor);

    B4:
        UnresolvedCall();
    }

    public void SetPrimary()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x19 == 0) goto B4;
        UI.UIPartsCommonButton.GetSpriteName(/* … */);
        SpriteAtlasUtility.GetSprite(/* … */);
        UnityEngine.UI.Image.set_sprite(/* … */);

    B8:
        TailCall(Sekai.UI.UIPartsCommonButton.SetGlowCoverColor);

    B4:
        UnresolvedCall();
    }

    private void SetSize()
    {
        UI.UIPartsCommonButton.GetSizeDelta(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B2:
        UnresolvedCall();
    }

    public void SetSize(UIPartsCommonButton.SizeEnum size)
    {
        UI.UIPartsCommonButton.GetSizeDelta(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B2:
        UnresolvedCall();
    }

    public void SetText(string text)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void SetWordingKey(string wordingKey)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public CustomImage get_BaseImage()
    {
        return Result();
    }

    private string get_ButtonTypeName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public CustomButton get_CustomButton()
    {
        return Result();
    }

}
