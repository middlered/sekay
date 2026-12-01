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
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void EnableClick()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    private string GetUnitIconSpriteName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        // cmp w8, #3
        if (ArmCondition.GT) goto B27;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        return Result();

    B27:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return Result();

    B31:
        return Result();

    B4:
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
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        return Result();

    B17:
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
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetActiveIndexImage(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B9:
        if (x19 == 0) goto B11;

    B14:
        // cmp w20, #0
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B14;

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
