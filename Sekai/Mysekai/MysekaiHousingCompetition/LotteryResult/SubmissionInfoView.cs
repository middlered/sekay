// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class SubmissionInfoView
{
    public SubmissionInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    private void HideSubmittedInfo()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Refresh(bool hasSubmitted)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetEnable(bool enable, bool coverInteractable = true)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B4:
        UnresolvedCall();
    }

    public void Setup(Action onSubmitSelected, Action onShowSubmittedInfo, bool enableSubmitButton)
    {
        Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView.SetEnable(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void ShowSubmittedInfo()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
