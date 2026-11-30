// Sekai.Core.VirtualLive.BaseFrontView
namespace Sekai.Core.VirtualLive;

class BaseFrontView
{
    public BaseFrontView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Back()
    {
        return;
    }

    public virtual void Fade(Color color, float duration, float offset = 0)
    {
        return;
    }

    public float GetAlpha()
    {
        return Result();
    }

    public virtual void SetActiveCountDown(IState state, bool active)
    {
        return;
    }

    public virtual void SetAlpha(float alpha)
    {
        return;
    }

    public virtual void Setup(VirtualLiveController controller)
    {
        UnresolvedCall();
        return;
    }

    public virtual void UpdateCountDown(long timeMs)
    {
        return;
    }

}
