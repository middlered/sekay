// Sekai.RateChoiceGachaSelectedCardList
namespace Sekai;

class RateChoiceGachaSelectedCardList
{
    public RateChoiceGachaSelectedCardList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RateChoiceCardList.Dispose);

    B2:
        UnresolvedCall();
    }

    public void HideSelectedFrame()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RateChoiceCardList.RefreshSelectedFrame);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterRateChoiceGachaWishModel rateChoiceGachaWish, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onClickCell, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onLongPressCell)
    {
        if (x0 == 0) goto B7;
        RateChoiceCardList.Setup(/* … */);
        if (x0 == 0) goto B7;
        RateChoiceCardList.GetGridWidth(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        if (x0 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public void ShowSelectedFrame(int cellIndex)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RateChoiceCardList.RefreshSelectedFrame);

    B2:
        UnresolvedCall();
    }

    public void UpdateSelectedCards(IReadOnlyList<MasterGachaDetail> selectedDetails)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RateChoiceCardList.UpdateCards);

    B2:
        UnresolvedCall();
    }

}
