// Sekai.UI.UIPartsWorldBloomEventBonusValueGroup
namespace Sekai.UI;

class UIPartsWorldBloomEventBonusValueGroup
{
    static UIPartsWorldBloomEventBonusValueGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UIPartsWorldBloomEventBonusValueGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Image.set_preserveAspect(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Image.set_preserveAspect);

    B3:
        UnresolvedCall();
    }

    public void DisableDeckTypeSwitchButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void EnableDeckTypeSwitchButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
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

    public void SetOnClickChangeDeckTypeButton(Action onClick)
    {
        TailCall(Unresolved);
    }

    public void SetOnClickInfoButton(Action onClick)
    {
        TailCall(Unresolved);
    }

    public void Setup(Sprite pointIconSprite, Nullable<decimal> pointBonusRate, Sprite badgeIconSprite, Nullable<decimal> badgeBonusRate, UIPartsWorldBloomEventBonusValueGroup.ViewType viewType)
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x25 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x25 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B59;
        if (x0 == 0) goto B55;
        AtlasImage.set_SpriteName(/* … */);
        goto B19;

    B59:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Debug.LogError(/* … */);

    B19:
        if (x0 == 0) goto B55;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B55;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B28:
        if (w8 == 0) goto B54;

    B29:
        System.Decimal.Floor(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B55;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B32:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B55;
        CallIndirect(x9);
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B66;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B66;

    B40:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Decimal.Floor(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B55;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B48:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B55;
        CallIndirect(x9);
        UI.UIPartsWorldBloomEventBonusValueGroup.SetupChangeDeckTypeButton(/* … */);
        UI.UIPartsWorldBloomEventBonusValueGroup.SetupBonusInfoButton(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B58;
        return;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B54:
        UnresolvedCall();
        goto B29;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();
    }

    private void SetupBonusInfoButton()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetupChangeDeckTypeButton(UIPartsWorldBloomEventBonusValueGroup.ViewType viewType)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp w20, #0
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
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

    private Action get_OnClickChangeDeckTypeButton()
    {
        return Result();
    }

    private Action get_OnClickInfoButton()
    {
        return Result();
    }

    private void set_OnClickChangeDeckTypeButton(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_OnClickInfoButton(Action value)
    {
        TailCall(Unresolved);
    }

}
