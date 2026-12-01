// Sekai.UI.UIPartsCommonEventBonusTargetGroup
namespace Sekai.UI;

class UIPartsCommonEventBonusTargetGroup
{
    static UIPartsCommonEventBonusTargetGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UIPartsCommonEventBonusTargetGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void HideIconsFrom(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w19, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickInfoButton(Action action)
    {
        TailCall(Unresolved);
    }

    public void Setup(IReadOnlyList<ValueTuple<int, UnitType>> bonusCharacters, IReadOnlyList<CardAttributeType> bonusAttributeTypes, UnitType bonusUnitType)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UI.UIPartsCommonEventBonusTargetGroup.SetupAttributeIcons(/* … */);
        if (w20 == 0) goto B6;
        UI.UIPartsCommonEventBonusTargetGroup.HideIconsFrom(/* … */);
        if (x0 == 0) goto B8;
        UIPartsLogoThumbnail.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsLogoThumbnail.Setup);

    B6:
        if (x0 == 0) goto B8;
        UIPartsLogoThumbnail.SetActive(/* … */);
        TailCall(Sekai.UI.UIPartsCommonEventBonusTargetGroup.SetupCharacterIcons);

    B8:
        UnresolvedCall();
    }

    private void SetupAttributeIcons(IReadOnlyList<CardAttributeType> bonusAttributeTypes)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w22, #1
        if (ArmCondition.LT) goto B21;

    B7:
        if (x0 == 0) goto B24;
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B24;
        UIPartsAttributeIcon.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        // cmp x8, x1
        if (ArmCondition.NE) goto B25;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w22
        if (ArmCondition.LT) goto B7;
        goto B21;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B21:
        if (x0 == 0) goto B24;
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void SetupCharacterIcons(IReadOnlyList<ValueTuple<int, UnitType>> bonusCharacters)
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

    B2:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B7;

    B4:

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B10;
        goto B33;

    B9:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B33;

    B10:
        if (x0 == 0) goto B40;
        // cmp w21, w8
        if (ArmCondition.LT) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnitUtility.GetUnitColor(/* … */);
        if (x22 == 0) goto B40;
        UIPartsCharacterIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 != 0) goto B4;
        goto B7;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        UI.UIPartsCommonEventBonusTargetGroup.HideIconsFrom(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

}
