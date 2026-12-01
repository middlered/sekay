// Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView
namespace Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu;

class HeaderMenuView
{
    public HeaderMenuView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Dispose);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ReviewStatusChanged()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.ReviewStatusChanged);

    B5:
        UnresolvedCall();
    }

    public void Setup(Action onShowEntryDetail, Action onChangeReviewStatus, ReviewButtonData reviewButtonData)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Setup);

    B2:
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

}
