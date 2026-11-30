// Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView
namespace Sekai.StoryFavorite;

class StoryFavoriteCommentStatisticsView
{
    public StoryFavoriteCommentStatisticsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveOpenCommentDialogButton(bool active)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B4:
        UnresolvedCall();
    }

    public void SetFavoriteUserInformationText(string randomPickUserName, int commentedUserCount)
    {
        // Generated implementations: 1, 492 bytes total.
        StoryFavorite.StoryFavoriteCommentStatisticsView.<SetFavoriteUserInformationText>g__GetFavoriteUserInformationText|8_0(/* … */);
        if (x19 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickOpenCommentDialogButton(Action action)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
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
