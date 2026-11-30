// Sekai.CellPhoneTournamentContentView
namespace Sekai;

class CellPhoneTournamentContentView
{
    public CellPhoneTournamentContentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(Action onClickHighScoreButton)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveGrayOutCover(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetHighScore(UserPreliminaryTournamentLiveResultModel tournamentLiveResult)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        _ = UserPreliminaryTournamentLiveResultModel.ExistsScore;
        if (x20 == 0) goto B4;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B4:
        UnresolvedCall();
    }

}
