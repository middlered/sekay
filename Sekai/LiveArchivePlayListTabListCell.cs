// Sekai.LiveArchivePlayListTabListCell
namespace Sekai;

class LiveArchivePlayListTabListCell
{
    public LiveArchivePlayListTabListCell()
    {
        TailCall(Sekai.UIPartsTabListCellBase..ctor);
    }

    public override void ChangeNotSelectedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsTabListCellBase.ChangeNotSelectedDisplay(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public override void ChangeSelectDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsTabListCellBase.ChangeSelectDisplay(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public void EnabledLock(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public LiveArchivePlayListTabListCell GetInstance()
    {
        return Result();
    }

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UIPartsTabListCellBase.Setup(/* … */);
        if (x0 == 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public bool get_ButtonInteractable()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_ButtonInteractable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void set_Lock(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
