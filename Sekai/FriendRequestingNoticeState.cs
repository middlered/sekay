// Sekai.FriendRequestingNoticeState
namespace Sekai;

class FriendRequestingNoticeState
{
    public FriendRequestingNoticeState(ScreenLayerInsertNoti owner, float animeWaitTimeSec, float checkedAnimeWaitTimeSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private UniTask AnimeAsync(CancellationToken cancelToken, int createTaskCount)
    {
        // Async MoveNext: 6372 bytes, 531 blocks, 190 conditional branches.
        // Async call: CP.Extensions.StringExtensions.ChangeNonBreakingSpace x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.FriendRequestNoticeCell.Refresh x1
        // Async call: Sekai.FriendRequestNoticeCell.SetEnableButton x3
        // Async call: Sekai.FriendRequestNoticeCell.get_RequestTextLength x1
        // Async call: Sekai.InsertNoticeRoot.PlayInAnime x2
        // Async call: Sekai.InsertNoticeRoot.PlayOutAnime x2
        // Async call: Sekai.ScreenLayerInsertNoti.GotoNextState x1
        // Async call: Sekai.ScreenLayerInsertNoti.RegisterWaitTimeSecAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x2
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x14
        // Async call: System.Object..ctor x2
        // Async call: System.String.Format x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.String.Trim x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x4
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Generated implementations: 4, 6488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnApproveRequest(CancellationToken cancelToken, int index)
    {
        TailCall(Sekai.FriendRequestingNoticeState.OnRequestApproveOrRejectAnime);
    }

    public override void OnEnter()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B47;
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        // cmp w23, #4
        if (ArmCondition.LT) goto B28;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        OtherNoticeCountCell.Refresh(/* … */);

    B28:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.activeSelf;
        if (x8 == 0) goto B47;
        // cmp w8, #4
        if (x8 == 0) goto B47;

    B35:
        if (x0 == 0) goto B47;
        // cmp w20, w9
        if (ArmCondition.GE) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        InsertNoticeRoot.ResetTween(/* … */);
        if (x8 != 0) goto B35;
        goto B47;

    B40:
        if (x0 == 0) goto B47;
        InsertNoticeRoot.ResetTween(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        // cmp w23, w8
        if (x0 == 0) goto B47;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B47:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        // Generated implementations: 1, 128 bytes total.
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
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B37;

    B6:
        if (x0 == 0) goto B37;
        // cmp w20, w9
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        InsertNoticeRoot.ResetTween(/* … */);
        if (x8 != 0) goto B6;
        goto B37;

    B11:
        if (x0 == 0) goto B37;
        InsertNoticeRoot.ResetTween(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B22;
        if (x21 == 0) goto B23;

    B20:
        if (x20 != 0) goto B26;
        goto B37;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B30;
        // cmp w2, #1
        if (ArmCondition.LT) goto B31;
        System.Array.Clear(/* … */);
        goto B31;

    B30:

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B35;
        // cmp w2, #1
        if (ArmCondition.LT) goto B36;
        System.Array.Clear(/* … */);
        goto B36;

    B35:

    B36:
        UnresolvedCall();
        return;

    B37:
        UnresolvedCall();
    }

    private void OnRejectRequest(CancellationToken cancelToken, int index)
    {
        TailCall(Sekai.FriendRequestingNoticeState.OnRequestApproveOrRejectAnime);
    }

    private void OnRequestApproveOrRejectAnime(CancellationToken cancelToken, int index, bool approve)
    {
        // Async MoveNext: 7704 bytes, 571 blocks, 209 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.FriendRequestNoticeCell.EnableApproveContent x1
        // Async call: Sekai.FriendRequestNoticeCell.EnableRejectContent x1
        // Async call: Sekai.FriendRequestNoticeCell.SetEnableButton x1
        // Async call: Sekai.FriendUtility.ApprovalRequestAsync x1
        // Async call: Sekai.FriendUtility.RejectRequestAsync x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.InsertNoticeRoot.MoveAnime x1
        // Async call: Sekai.InsertNoticeRoot.PlayInAnime x2
        // Async call: Sekai.InsertNoticeRoot.PlayOutAnime x2
        // Async call: Sekai.ScreenLayerInsertNoti.CancelFriendNotice x1
        // Async call: Sekai.ScreenLayerInsertNoti.PauseCalcWaitTime x1
        // Async call: Sekai.ScreenLayerInsertNoti.RegisterWaitTimeSecAsync x1
        // Async call: Sekai.ScreenLayerInsertNoti.ResumeCalcWaitTime x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x13
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 3, 7904 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnUpdate()
    {
        return;
    }

}
