// Sekai.UI.ButtonViewInteractionBase
namespace Sekai.UI;

class ButtonViewInteractionBase
{
    protected ButtonViewInteractionBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void KillFadeTween()
    {
        return;
    }

    public virtual void OnButtonViewDisabled()
    {
        return;
    }

    public virtual void OnButtonViewEnabled()
    {
        return;
    }

    public virtual void OnPressed()
    {
        return;
    }

    public virtual void OnReleased()
    {
        return;
    }

    public virtual void ResetInteraction()
    {
        return;
    }

    protected virtual float get_FadeInTime()
    {
        return Result();
    }

    protected virtual float get_FadeOutTime()
    {
        return Result();
    }

}
