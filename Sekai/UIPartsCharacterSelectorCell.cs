// Sekai.UIPartsCharacterSelectorCell
namespace Sekai;

class UIPartsCharacterSelectorCell
{
    public UIPartsCharacterSelectorCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>..ctor);
    }

    protected override Color GetTextColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w20 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B12;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w19 != 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        goto B29;

    B8:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        return Result();

    B12:
        UnresolvedCall();
    }

    private Color GetUnitImageColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B9;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        // cmp w8, #0
        if (w10 != 0) goto B8;
        goto B7;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private UniTask LoadCharacterSDImageAsync(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetSDCharacterSpriteName(/* … */);
        if (x20 == 0) goto B6;
        AtlasImage.set_SpriteName(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private UniTask LoadUnitImageAsync(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x20 == 0) goto B7;

    B3:
        AtlasImage.set_SpriteName(/* … */);
        if (w8 == 0) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x20 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        return Result();
    }

    private void OnSetSelectedCallback(bool isSelected)
    {
        UIPartsCharacterSelectorCell.SetSelectedImageColor(/* … */);
        UIPartsCharacterSelectorCell.SwitchTitleLabel(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w21 & (1UL << 0)) == 0) goto B18;
        if (x0 == 0) goto B13;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        // cmp w8, #0
        if (w10 != 0) goto B11;
        goto B6;

    B18:
        if (w8 != 0) goto B11;

    B6:
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    private void SetSelectedImageColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B15;
        if (x11 == 0) goto B8;
        if (x0 == 0) goto B8;
        goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B8;

    B18:
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SetTitle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B24;
        goto B21;

    B9:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B24;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B15:
        if (x0 == 0) goto B24;
        goto B20;

    B17:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;

    B20:

    B21:
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x19 == 0) goto B24;
        CallIndirect(x9);
        return;

    B24:
        UnresolvedCall();
    }

    public override void Setup(UIPartsCharacterSelectorCell.ViewData viewData)
    {
        // Generated implementations: 1, 156 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();

    B10:
        UI.UIPartsSelectorCellBase<object>.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Cysharp.Threading.Tasks.UniTask.Void(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    private void SwitchTitleLabel(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        CallIndirect(x9);
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        goto B31;

    B27:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;

    B31:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
