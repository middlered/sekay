// Sekai.UIPartsCharacterSelectorCell
namespace Sekai;

class UIPartsCharacterSelectorCell
{
    public UIPartsCharacterSelectorCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.UIPartsSelectorCellBase<object>..ctor);
    }

    protected override Color GetTextColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B12;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        return Result();

    B12:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsCharacterSelectorCell.SetSelectedImageColor(/* … */);
        UIPartsCharacterSelectorCell.SwitchTitleLabel(/* … */);
        if (w21 == 0) goto B8;
        if (x0 == 0) goto B13;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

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
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B7;
        if (x11 == 0) goto B12;
        if (x19 == 0) goto B12;
        goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B12;

    B11:
        CallIndirect(x9);
        return;

    B12:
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B24;
        goto B21;

    B9:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B15;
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
        // Generated implementations: 1, 164 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B10;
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
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w19 == 0) goto B4;
        if (x0 == 0) goto B14;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        goto B5;

    B4:

    B5:
        if (x21 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w19 == 0) goto B10;
        if (x0 == 0) goto B14;
        _ = UIPartsCharacterSelectorCell.ViewData.IsPiapro;
        goto B11;

    B10:

    B11:
        if (x21 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
