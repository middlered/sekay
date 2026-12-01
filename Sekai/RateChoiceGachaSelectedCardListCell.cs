// Sekai.RateChoiceGachaSelectedCardListCell
namespace Sekai;

class RateChoiceGachaSelectedCardListCell
{
    public RateChoiceGachaSelectedCardListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Deselect()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomImage.Hide);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B5;
        if (x10 == 0) goto B3;
        goto B4;

    B3:

    B4:
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnLongPressCell()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;
    }

    public void Select()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomImage.Show);

    B2:
        UnresolvedCall();
    }

    public void SetCard(RateChoiceGachaSelectedCardListCell.ViewData viewData)
    {
        UnresolvedCall();
        if (x0 == 0) goto B8;
        GachaSelectCellThumbnail.Show(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        GachaSelectCellThumbnail.Setup(/* … */);
        if (x0 == 0) goto B8;
        GachaSelectCellThumbnail.SetTypeBoard(/* … */);
        if (x0 == 0) goto B8;
        GachaSelectCellThumbnail.SetObtainedSymbol(/* … */);
        if (x0 == 0) goto B8;
        GachaSelectCellThumbnail.DisableThumbnailButton(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.Hide);

    B8:
        UnresolvedCall();
    }

    public void SetEmpty()
    {
        UnresolvedCall();
        if (x0 == 0) goto B4;
        GachaSelectCellThumbnail.SetObtainedSymbol(/* … */);
        if (x0 == 0) goto B4;
        GachaSelectCellThumbnail.Hide(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomImage.Hide);

    B4:
        UnresolvedCall();
    }

    public void Setup(int cellIndex, Action<int, MasterGachaDetail> onClick, Action<int, MasterGachaDetail> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x22 == 0) goto B7;
        // cmp x8, #0
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;

    B5:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        // cmp x8, #0
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

}
