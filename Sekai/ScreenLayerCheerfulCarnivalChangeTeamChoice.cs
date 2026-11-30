// Sekai.ScreenLayerCheerfulCarnivalChangeTeamChoice
namespace Sekai;

class ScreenLayerCheerfulCarnivalChangeTeamChoice
{
    public ScreenLayerCheerfulCarnivalChangeTeamChoice()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask ChangeTeamAsync()
    {
        // Async MoveNext: 1392 bytes, 85 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.EventUtility.JoinTeamRequestAsync x1
        // Async call: Sekai.MasterDataManager.GetCheerfulCarnivalSummary x1
        // Async call: Sekai.ScreenManager.RemoveScreen x2
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.TimeUtility.IsPassedCurrentTime x1
        // Generated implementations: 2, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Finish()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnExecuteBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B12;
        TailCall(Sekai.TalkWindow.OnClick);

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        _ = AnswerChoiceDialog.SelectableAnswerCount;
        TailCall(Sekai.AnswerChoiceDialog.AnswerAt);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        ScreenLayer.OnFinishStartAnimation(/* … */);
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.OnFinishStartAnimation(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        TailCall(Unresolved);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B50;
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B28;
        goto B50;

    B9:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B11:
        if (w8 == 0) goto B25;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B50;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;

    B22:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B27:
        if (x19 == 0) goto B50;

    B28:
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B50;
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B50;
        if (w8 == 0) goto B55;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        TalkWindow.Init(/* … */);
        ScreenLayerCheerfulCarnivalChangeTeamChoice.PlayFirstSerif(/* … */);
        return;

    B37:
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B39:
        if (w8 == 0) goto B53;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (w8 == 0) goto B49;

    B46:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;

    B47:
        ScreenManager.RemoveScreen(/* … */);
        return;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B49:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B47;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B55:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayFirstSerif()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        TalkWindow.SetWordsInfo(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.TalkWindow.Play);

    B5:
        UnresolvedCall();
    }

    private void PlaySecondSerif()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        TalkWindow.SetWordsInfo(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.TalkWindow.Play);

    B5:
        UnresolvedCall();
    }

    private void ShowFirstChoiceDialog()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        AnswerChoiceDialog.Setup(/* … */);
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void ShowSecondChoiceDialog()
    {
        // Generated implementations: 1, 308 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        AnswerChoiceDialog.Setup(/* … */);
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public Action get_OnTeamChange()
    {
        return Result();
    }

    public void set_OnTeamChange(Action value)
    {
        TailCall(Unresolved);
    }

}
