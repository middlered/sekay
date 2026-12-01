// Sekai.RankLive.ScreenLayerRankLiveRecord
namespace Sekai.RankLive;

class ScreenLayerRankLiveRecord
{
    public ScreenLayerRankLiveRecord()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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
        // Async MoveNext: 2844 bytes, 222 blocks, 75 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.FixedSizeReuseScroller.Refresh x1
        // Async call: Sekai.MasterDataManager.GetMasterRankMatchClass x1
        // Async call: Sekai.MasterDataManager.GetMasterRankMatchTier x1
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.RankLive.RankIconView.Refresh x1
        // Async call: Sekai.RankLive.RankIconView.RefreshNotFixed x2
        // Async call: Sekai.RankLive.RankIconView.SetLoopEffect x1
        // Async call: Sekai.RankLive.UIPartsRankLiveSeasonLogo.Refresh x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeasonLast x1
        // Async call: Sekai.RankMatchUtility.GetSeasonJoinStatusOf x1
        // Async call: Sekai.RankMatchUtility.GetUserRankMatchSeasonLast x1
        // Async call: Sekai.RankMatchUtility.GetUserRankMatchSeasonNotInSession x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x11
        // Async call: Sekai.UI.CustomTextMesh.SetWordingKey x5
        // Async call: System.Int32.ToString x1
        // Async call: System.Single.ToString x2
        // Async call: UnityEngine.Component.get_gameObject x9
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener x1
        // Async call: UnityEngine.GameObject.SetActive x11
        // Generated implementations: 3, 3200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xfa
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xfc
        if (ArmCondition.EQ) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B16;
        OutGameController.PlayBgm(/* … */);

    B15:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B16:
        UnresolvedCall();
    }

}
