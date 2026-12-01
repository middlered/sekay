// Sekai.SuperVirtualLive.LobbyController
namespace Sekai.SuperVirtualLive;

class LobbyController
{
    public LobbyController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void CheckGoToLive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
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
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x6e
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void CreateUIScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B10:
        UnresolvedCall();
    }

    private void GoToLive()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        SuperVirtualLive.LobbyPlayerController.ReadyForLive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.DisableTapScreen(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B9:
        UnresolvedCall();
    }

    private void OnGotoLiveFinished(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w19 == 0) goto B10;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        VirtualLiveBootData.SetUpColorfulPassItemMaster(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void PreExit()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.PreExit);
    }

    public override UniTask StartLobby()
    {
        // Async MoveNext: 1840 bytes, 113 blocks, 45 conditional branches.
        // Async call: Sekai.ScreenManager.FadeIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SuperVirtualLive.LobbyController.CreateUIScreen x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.Initialize x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.PreSetupMultiplayController x1
        // Async call: Sekai.SuperVirtualLive.LobbyMultiplayController.CreateInstance x1
        // Async call: Sekai.SuperVirtualLive.LobbyMultiplayController.Setup x1
        // Async call: Sekai.SuperVirtualLive.MatchingController.Destroy x1
        // Async call: Sekai.SuperVirtualLive.MatchingController.get_Exsits x1
        // Async call: Sekai.TutorialUtility.ShowTutorialSlideByType x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        SuperVirtualLive.PlayerManager.UpdateManager(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public LobbyMultiplayController get_MultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

}
