// Sekai.ScreenLayerStreamingLiveLobbyCutscene
namespace Sekai;

class ScreenLayerStreamingLiveLobbyCutscene
{
    public ScreenLayerStreamingLiveLobbyCutscene()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void DisableSkip()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnDownSkipButton()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void StartCutscene(bool useSkip, Action onSkip)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void StopCutscene()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
