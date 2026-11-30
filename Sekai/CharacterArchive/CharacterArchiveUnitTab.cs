// Sekai.CharacterArchive.CharacterArchiveUnitTab
namespace Sekai.CharacterArchive;

class CharacterArchiveUnitTab
{
    public CharacterArchiveUnitTab()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DisableClick()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

    public void EnableClick()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

    private string GetUnitIconSpriteName()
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

    B2:
        // cmp w8, #5
        if (ArmCondition.HI) goto B5;
        TailJumpIndirect(x10);
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B7:
        if (w8 == 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(UnitType unitType, Action<UnitType> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x20 != 0) goto B8;
        goto B10;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B10;

    B8:
        CallIndirect(x9);
        CharacterArchive.CharacterArchiveUnitTab.GetUnitIconSpriteName(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B10:
        UnresolvedCall();
    }

    private void OnClickTab()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SetActiveIndexImage(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x19 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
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

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
