// Sekai.Result.ResultScreenBase
namespace Sekai.Result;

class ResultScreenBase
{
    protected ResultScreenBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual float GetEndAnimationTime()
    {
        return Result();
    }

    public virtual float GetStartAnimationTime()
    {
        return Result();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
