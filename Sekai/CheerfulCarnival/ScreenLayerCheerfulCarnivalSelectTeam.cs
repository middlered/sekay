// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalSelectTeam
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalSelectTeam
{
    public ScreenLayerCheerfulCarnivalSelectTeam()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2480 bytes, 146 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.EventUtility.GetCheerfulCarnivalMinimumRequiredBundleNamesFrom x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        CheerfulCarnival.SelectTeamController.Finalzie(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x19 == 0) goto B15;
        TailCall(Sekai.ScreenLayerHeader.ShowScreen);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B14:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;
        goto B11;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x19 == 0) goto B11;
        ScreenLayerHeader.ShowBackUIScreen(/* … */);
        ScreenLayerHeader.ShowScreen(/* … */);
        ScreenLayerHeader.ShowPlayerInfo(/* … */);
        ScreenLayerHeader.set_EnableButton(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableBackUIScreen);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B50;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        // cmp w10, w9
        if (ArmCondition.LO) goto B44;
        // cmp x8, x1
        if (ArmCondition.NE) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B62:
        if (x9 == 0) goto B63;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B63:
        UnresolvedCall();
        goto B64;

    B30:

    B64:
        CallIndirect(x9);

    B32:
        if (x20 != 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        goto B43;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;

    B41:
        if (x19 == 0) goto B50;
        ScreenLayerHeader.set_EnableButton(/* … */);
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B49;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B62;
        goto B32;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask OnInitializeAsync()
    {
        // Async MoveNext: 2068 bytes, 143 blocks, 49 conditional branches.
        // Async call: Sekai.CheerfulCarnival.GetUserTeamMemberCountResponce.Data.get_TeamStatus x1
        // Async call: Sekai.CheerfulCarnival.SelectTeamController.Initialize x1
        // Async call: Sekai.CheerfulCarnival.SelectTeamController.TeamViewInfo..ctor x1
        // Async call: Sekai.EventUtility.GetTeamMemberCountRequestAsync x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalSummaryFrom x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalTeams x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 2080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectedTeam(int teamId)
    {
        // Async MoveNext: 4780 bytes, 292 blocks, 111 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.CheerfulCarnival.SelectTeamController.DeselectAll x2
        // Async call: Sekai.CheerfulCarnival.SelectTeamController.PlayAnnounce x1
        // Async call: Sekai.CheerfulCarnival.SelectTeamController.set_Interactable x2
        // Async call: Sekai.Common2ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.EventUtility.JoinTeamRequestAsync x1
        // Async call: Sekai.EventUtility.OpenSelectableDialog x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalTeams x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Transform.GetEnumerator x1
        // Generated implementations: 8, 4956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
