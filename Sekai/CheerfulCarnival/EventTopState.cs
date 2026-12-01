// Sekai.CheerfulCarnival.EventTopState
namespace Sekai.CheerfulCarnival;

class EventTopState
{
    public EventTopState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnClickVLLobby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualLive.VirtualLiveLobbyStarter>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        VirtualLive.VirtualLiveLobbyStarter.Execute(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        // Generated implementations: 6, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        _ = CheerfulCarnival.TeamResultController.NewestResultRewardData;
        if (x0 == 0) goto B62;
        _ = CheerfulCarnival.MasterCheerfulCarnivalResultReward.TermType;
        // cmp w0, #2
        if (ArmCondition.LO) goto B42;
        if (ArmCondition.NE) goto B59;
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B38:
        if (w8 == 0) goto B55;

    B39:
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B40:
        if (x20 != 0) goto B57;
        goto B62;

    B42:
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B44:
        if (w8 == 0) goto B50;

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B46:
        if (x20 != 0) goto B52;
        goto B62;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B51:
        UnresolvedCall();
        if (x20 == 0) goto B62;

    B52:
        goto B58;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B56:
        UnresolvedCall();
        if (x20 == 0) goto B62;

    B57:

    B58:
        CheerfulCarnival.EventMainState.ChangeStateTo(/* … */);

    B59:
        if (x0 == 0) goto B62;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.SetupNewStoryBadge(/* … */);
        if (x0 == 0) goto B62;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.SetupBonusMissionButton);

    B62:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B25:
        UnresolvedCall();
    }

    private void OnFinishVLTutorialStory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        if (x8 == 0) goto B14;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x20 == 0) goto B14;
        OutGameController.PlayMenuBGM(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B14:
        UnresolvedCall();
    }

    private void OnFinishVLTutorialStoryPreTransition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B11;

    B6:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B11:
        UnresolvedCall();
    }

}
