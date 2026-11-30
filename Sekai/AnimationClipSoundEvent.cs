// Sekai.AnimationClipSoundEvent
namespace Sekai;

class AnimationClipSoundEvent
{
    public AnimationClipSoundEvent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnFadePlaySE(string input)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnFadeSEVolume(string input)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnFadeStopSE(string input)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnPlaySE(string input)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnStopSE()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private Action<string> get_OnFadePlaySeAction()
    {
        return Result();
    }

    private Action<string> get_OnFadeSeVolumeAction()
    {
        return Result();
    }

    private Action<string> get_OnFadeStopSeAction()
    {
        return Result();
    }

    private Action<string> get_OnPlaySeAction()
    {
        return Result();
    }

    private Action get_OnStopSeAction()
    {
        return Result();
    }

    public void set_OnFadePlaySeAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFadeSeVolumeAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFadeStopSeAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPlaySeAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStopSeAction(Action value)
    {
        TailCall(Unresolved);
    }

}
