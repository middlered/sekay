// Sekai.StreamingLive.LobbyLiveStatusView
namespace Sekai.StreamingLive;

class LobbyLiveStatusView
{
    public LobbyLiveStatusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.set_playOnAwake);

    B5:
        UnresolvedCall();
    }

    private void OnClickLive()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLive masterVirtualLive, MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        StreamingLive.LobbyLiveStatusView.UpdateContent(/* … */);
        TailCall(Sekai.StreamingLive.LobbyLiveStatusView.Setup);
    }

    public void Setup(MasterVirtualLive masterVirtualLive, MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        StreamingLive.LobbyLiveStatusView.UpdateContent(/* … */);
        TailCall(Sekai.StreamingLive.LobbyLiveStatusView.Setup);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, w0
        if (ArmCondition.NE) goto B5;
        goto B6;

    B20:
        if (w8 == 0) goto B22;
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        // cmp w8, w0
        if (ArmCondition.EQ) goto B6;

    B5:
        StreamingLive.LobbyLiveStatusView.UpdateContent(/* … */);

    B6:
        return;

    B22:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        // cmp w8, w0
        if (ArmCondition.NE) goto B5;
        goto B6;

    B12:
        UnresolvedCall();
    }

    private void UpdateContent()
    {
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.ParticleSystem.Play);

    B7:
        if (x0 == 0) goto B11;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public bool get_IsOpened()
    {
        return Result();
    }

    public Action get_OnGotoLive()
    {
        return Result();
    }

    private void set_IsOpened(bool value)
    {
        return;
    }

    public void set_OnGotoLive(Action value)
    {
        TailCall(Unresolved);
    }

}
