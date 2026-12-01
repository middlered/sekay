// Sekai.UI.UIPartsWorldBloomTypeBonusTargetGroup
namespace Sekai.UI;

class UIPartsWorldBloomTypeBonusTargetGroup
{
    public UIPartsWorldBloomTypeBonusTargetGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public void Setup(IReadOnlyList<int> bonusCharacterIds, UnitType unitType)
    {
        // Generated implementations: 3, 196 bytes total.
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

    B2:
        if (x0 == 0) goto B86;
        // cmp w21, #0
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x20 == 0) goto B86;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #5
        if (ArmCondition.GE) goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B25;
        if (x22 != 0) goto B29;
        goto B26;

    B20:
        CallIndirect(x8);
        // cmp w0, #5
        if (ArmCondition.LT) goto B14;

    B21:
        if (x0 == 0) goto B86;
        UIPartsLogoThumbnail.Setup(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B86;
        if (x9 == 0) goto B102;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B102:
        UnresolvedCall();
        goto B103;

    B42:

    B103:
        CallIndirect(x9);

    B44:
        if (x20 == 0) goto B79;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x20 == 0) goto B81;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x8 == 0) goto B82;
        // cmp w9, w10
        if (ArmCondition.HS) goto B84;
        if (x20 == 0) goto B80;
        UIPartsCharacterIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B44;

    B64:
        if (x21 == 0) goto B72;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);

    B72:
        if (x20 != 0) goto B87;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B75;
        if (w22 != 0) goto B78;

    B75:
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);

    B78:
        return;

    B79:
        UnresolvedCall();
        goto B85;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B65;
        goto B72;

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
