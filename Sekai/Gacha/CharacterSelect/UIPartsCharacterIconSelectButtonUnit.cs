// Sekai.Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit
namespace Sekai.Gacha.CharacterSelect;

class UIPartsCharacterIconSelectButtonUnit
{
    public UIPartsCharacterIconSelectButtonUnit()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearSelection()
    {
        if (x8 == 0) goto B20;
        goto B4;

    B2:
        UnityEngine.GameObject.SetActive(/* … */);

    B3:
        if (x8 == 0) goto B18;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B18;
        // cmp w21, w9
        if (ArmCondition.HS) goto B21;
        if (x24 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w9 == 0) goto B16;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B17;

    B15:
        UnresolvedCall();
        if (w9 != 0) goto B13;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B17:
        if (x0 != 0) goto B2;

    B18:
        UnresolvedCall();

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void OnIconTapped(int index, int characterId)
    {
        if (x8 == 0) goto B21;
        goto B4;

    B2:
        // cmp w21, w23
        UnityEngine.GameObject.SetActive(/* … */);

    B3:
        if (x8 == 0) goto B18;

    B4:
        // cmp w23, w9
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B18;
        // cmp w23, w9
        if (ArmCondition.HS) goto B22;
        if (x26 == 0) goto B18;
        // cmp w21, w23
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w9 == 0) goto B16;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B17;

    B15:
        UnresolvedCall();
        if (w9 != 0) goto B13;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B17:
        if (x0 != 0) goto B2;

    B18:
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void SetDotLineVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(int[] characterIds)
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x20 != 0) goto B9;
        goto B41;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B39;
        UnitLogoLoader.Load(/* … */);
        if (x20 == 0) goto B41;

    B9:
        if (x8 == 0) goto B41;
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w9, w10
        goto B21;

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B21:
        // cmp x22, x9
        if (ArmCondition.GE) goto B40;
        // cmp x22, x25
        if (ArmCondition.GE) goto B36;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B42;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B42;
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B42;
        if (x0 == 0) goto B39;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButton.Setup(/* … */);
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 != 0) goto B20;
        goto B39;

    B36:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B21;

    B39:
        UnresolvedCall();

    B40:

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    public bool TrySelectCharacter(int characterId)
    {
        if (x8 == 0) goto B32;
        goto B5;

    B2:
        // cmp w27, w20
        UnityEngine.GameObject.SetActive(/* … */);

    B3:
        // cmp w27, w20

    B4:
        if (x8 == 0) goto B30;

    B5:
        // cmp w23, w9
        if (ArmCondition.GE) goto B31;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B30;
        // cmp w23, w9
        if (ArmCondition.HS) goto B34;
        if (x26 == 0) goto B30;
        // cmp w27, w20
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w9 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B16:
        UnresolvedCall();
        if (w9 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x0 == 0) goto B30;
        // cmp w27, w20
        UnityEngine.GameObject.SetActive(/* … */);

    B20:
        if (x8 == 0) goto B30;
        // cmp w23, w9
        if (ArmCondition.HS) goto B34;
        if (x26 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w9 == 0) goto B28;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B29;

    B27:
        UnresolvedCall();
        if (w9 != 0) goto B25;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B29:
        if (x0 != 0) goto B2;

    B30:
        UnresolvedCall();

    B31:
        // tst w22, #1
        goto B33;

    B32:

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    public int get_SelectedCharacterId()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

}
