// Sekai.TutorialUnitQuestionAnim
namespace Sekai;

class TutorialUnitQuestionAnim
{
    public TutorialUnitQuestionAnim()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void OnFinishAnimation()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void StartAnimation(Action onFinished)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public Action get_OnFinish()
    {
        return Result();
    }

    private void set_OnFinish(Action value)
    {
        TailCall(Unresolved);
    }

}
