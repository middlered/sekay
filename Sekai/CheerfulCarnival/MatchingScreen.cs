// Sekai.CheerfulCarnival.MatchingScreen
namespace Sekai.CheerfulCarnival;

class MatchingScreen
{
    protected MatchingScreen()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void ExitProcess()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public virtual void InitComponent(MatchingController controller, MatchingRoomPartyView partyView, RectTransform animationRoot, Action onFinished)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public IMatchingScreen get_Next()
    {
        return Result();
    }

    private Action get_OnFinished()
    {
        return Result();
    }

    public void set_Next(IMatchingScreen value)
    {
        TailCall(Unresolved);
    }

    private void set_OnFinished(Action value)
    {
        TailCall(Unresolved);
    }

}
