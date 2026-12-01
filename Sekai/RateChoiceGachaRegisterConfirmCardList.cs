// Sekai.RateChoiceGachaRegisterConfirmCardList
namespace Sekai;

class RateChoiceGachaRegisterConfirmCardList
{
    public RateChoiceGachaRegisterConfirmCardList()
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

    public void Setup(MasterRateChoiceGachaWishModel rateChoiceGachaWish)
    {
        if (x0 == 0) goto B6;
        RateChoiceCardList.Setup(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        RateChoiceCardList.GetGridHeight(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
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
