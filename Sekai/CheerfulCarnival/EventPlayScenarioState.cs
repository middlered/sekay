// Sekai.CheerfulCarnival.EventPlayScenarioState
namespace Sekai.CheerfulCarnival;

class EventPlayScenarioState
{
    public EventPlayScenarioState(ScreenLayerCheerfulCarnivalTop owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnEnterd(object[] args)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B27;
        if (w9 == 0) goto B24;
        if (x20 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.LO) goto B9;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B20;

    B9:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B11:
        if (w8 == 0) goto B35;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B13:
        if (w8 == 0) goto B37;

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B29:
        if (w8 == 0) goto B17;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B31:
        if (w8 == 0) goto B19;

    B32:
        TailCall(CP.LogUtility.LogError);

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B37:
        UnresolvedCall();
        goto B26;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B19:
        UnresolvedCall();
        goto B32;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnFinishedRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (x19 == 0) goto B15;

    B10:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.ChangeStateTo);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    private void OnFinishedScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B33;

    B6:
        if (x8 == 0) goto B33;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        if (x20 == 0) goto B33;
        ScreenManager.ShowBackground(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        EventUtility.ConvertEventSoundBundleName(/* … */);
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        EventUtility.ConvertEventSoundName(/* … */);
        if (x20 == 0) goto B33;
        OutGameController.PlayMenuBGM(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B33;
        if (x21 == 0) goto B33;
        if (x20 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B24:
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B24;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UIUtility.ShowRewardDialog(/* … */);
        goto B30;

    B29:
        CheerfulCarnival.EventPlayScenarioState.OnFinishedRewardDialog(/* … */);

    B30:
        if (x0 == 0) goto B33;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.SetupNewStoryBadge(/* … */);
        if (x0 == 0) goto B33;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.SetupBonusMissionButton);

    B33:
        UnresolvedCall();
    }

    private UniTask OnProcessAsync(EventStoryEpisode episode)
    {
        // Async MoveNext: 2252 bytes, 132 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryScenarioName x1
        // Async call: Sekai.AssetBundleNames.GetEventStoryVoiceBundleName x1
        // Async call: Sekai.EventStoryEpisode.get_StoryType x1
        // Async call: Sekai.PostUserStoryAPI..ctor x1
        // Async call: Sekai.ScenarioUtility.PlayScenario x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StoryEndLogCallBack(UserStoryLogSetting setting, StoryType storyType, int episodeId)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Service.StoryDataService.SendLog(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

}
