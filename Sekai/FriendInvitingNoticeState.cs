// Sekai.FriendInvitingNoticeState
namespace Sekai;

class FriendInvitingNoticeState
{
    public FriendInvitingNoticeState(ScreenLayerInsertNoti owner, float animeWaitTimeSec, float checkedAnimeWaitTimeSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<InsertNoticeStateBase>(/* … */);
        return Result();
    }

    private UniTask AnimeAsync(CancellationToken cancelToken, int createTaskCount)
    {
        // Async MoveNext: 5940 bytes, 465 blocks, 172 conditional branches.
        // Async call: CP.Extensions.StringExtensions.ChangeNonBreakingSpace x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.FriendInviteNoticeCell.Refresh x1
        // Async call: Sekai.FriendInviteNoticeCell.SetEnableButton x3
        // Async call: Sekai.InsertNoticeRoot.PlayInAnime x2
        // Async call: Sekai.InsertNoticeRoot.PlayOutAnime x2
        // Async call: Sekai.ScreenLayerInsertNoti.GotoNextState x1
        // Async call: Sekai.ScreenLayerInsertNoti.RegisterWaitTimeSecAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x11
        // Async call: System.Object..ctor x2
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Generated implementations: 4, 6056 bytes total.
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

    public void FakeFinishRequest(string invitationId, bool isApprove)
    {
        FriendInvitingNoticeState.GetNoticeIndexAt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B3;
        if (x0 == 0) goto B4;
        _ = System.Threading.CancellationTokenSource.Token;
        TailCall(Sekai.FriendInvitingNoticeState.OnRequestApproveOrRejectAnime);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private int GetNoticeIndexAt(string invitationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        goto B5;

    B4:
        if (x8 == 0) goto B18;

    B5:
        if (x0 == 0) goto B18;
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private void OnApproveRequest(CancellationToken cancelToken, int index)
    {
        TailCall(Sekai.FriendInvitingNoticeState.OnRequestApproveOrRejectAnime);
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

    B2:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        // cmp w21, #4
        if (ArmCondition.LT) goto B18;
        FriendInvitingNoticeState.SetupOtherNotice(/* … */);

    B18:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if (x8 == 0) goto B29;
        // cmp w8, #4
        FriendInvitingNoticeState.ResetTweens(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w23, w8
        if (x0 == 0) goto B29;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B29:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B30;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        FriendInvitingNoticeState.ResetTweens(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B15;
        if (x21 == 0) goto B16;

    B13:
        if (x20 != 0) goto B19;
        goto B30;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B23;
        // cmp w2, #1
        if (ArmCondition.LT) goto B24;
        System.Array.Clear(/* … */);
        goto B24;

    B23:

    B24:
        UnresolvedCall();
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w2, #1
        if (ArmCondition.LT) goto B29;
        System.Array.Clear(/* … */);
        goto B29;

    B28:

    B29:
        TailCall(Unresolved);

    B30:
        UnresolvedCall();
    }

    private void OnRejectRequest(CancellationToken cancelToken, int index)
    {
        TailCall(Sekai.FriendInvitingNoticeState.OnRequestApproveOrRejectAnime);
    }

    private void OnRequestApproveOrRejectAnime(CancellationToken cancelToken, int index, bool approve, bool viewOnly = false)
    {
        // Async MoveNext: 6256 bytes, 493 blocks, 184 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.FriendInviteNoticeCell.EnableApproveContent x2
        // Async call: Sekai.FriendInviteNoticeCell.EnableRejectContent x2
        // Async call: Sekai.FriendInviteNoticeCell.SetEnableButton x1
        // Async call: Sekai.InsertNoticeRoot.MoveAnime x1
        // Async call: Sekai.InsertNoticeRoot.PlayInAnime x1
        // Async call: Sekai.InsertNoticeRoot.PlayOutAnime x2
        // Async call: Sekai.InvitationJoinOrganizer.Join x1
        // Async call: Sekai.InvitationUtility.Delete x1
        // Async call: Sekai.ScreenLayerInsertNoti.CancelFriendNotice x1
        // Async call: Sekai.ScreenLayerInsertNoti.PauseCalcWaitTime x1
        // Async call: Sekai.ScreenLayerInsertNoti.RegisterWaitTimeSecAsync x1
        // Async call: Sekai.ScreenLayerInsertNoti.ResumeCalcWaitTime x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x14
        // Async call: System.Object..ctor x3
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 5, 6752 bytes total.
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

    private void ResetTweens()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;

    B4:
        if (x0 == 0) goto B11;
        // cmp w20, w9
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        InsertNoticeRoot.ResetTween(/* … */);
        if (x8 != 0) goto B4;
        goto B11;

    B9:
        if (x0 == 0) goto B11;
        InsertNoticeRoot.ResetTween(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupOtherNotice(int totalCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
