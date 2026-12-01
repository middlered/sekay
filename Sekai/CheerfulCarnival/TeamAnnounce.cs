// Sekai.CheerfulCarnival.TeamAnnounce
namespace Sekai.CheerfulCarnival;

class TeamAnnounce
{
    public TeamAnnounce()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void BroadcastRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B3;
        if (x0 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        SuperVirtualLive.RoomBase.SendAnnounce(/* … */);
        return;

    B12:
        if (x19 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;
        goto B21;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B3;

    B21:
        CP.Realtime.Room.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.TeamAnnounce.RemoveListener);
    }

    private UniTask GetAnnouncesAsync(CancellationToken token)
    {
        // Async MoveNext: 2908 bytes, 170 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.TeamAnnounce.BroadcastRoom x1
        // Async call: Sekai.CheerfulCarnival.TeamAnnounce.StartAnnounce x1
        // Async call: Sekai.EventUtility.IsPlayableEvent x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 4, 3044 bytes total.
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

    private float GetValidTextSize()
    {
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B5;

    B3:
        CallIndirect(x9);

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B5:
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B3;
        if (x8 == 0) goto B12;
        goto B3;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public void InitComponent()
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

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B5:
        if (w8 == 0) goto B37;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, #0.0
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B50;
        CheerfulCarnival.TeamAnnounce.UpdateVisible(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w9 == 0) goto B56;
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 == 0) goto B29;

    B16:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        if (w8 != 0) goto B34;
        if (x20 == 0) goto B50;
        // cmp w11, w10
        if (ArmCondition.LO) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B49;

    B56:
        UnresolvedCall();
        CP.Realtime.Room.IsValid(/* … */);
        if (w0 != 0) goto B16;

    B29:
        // cmp w8, #2
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B37:
        UnresolvedCall();
        goto B6;

    B38:
        if (x20 == 0) goto B50;
        // cmp w11, w10
        if (ArmCondition.LO) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        CheerfulCarnival.CarnivalRoomBase.GetTeamOwner(/* … */);
        if (x0 == 0) goto B48;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B50;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B48:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);

    B49:
        UnresolvedCall();
        return;

    B50:
        UnresolvedCall();
    }

    private void OnReceiveAnnounce(CarnivalAnnoucePayload payload)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.CheerfulCarnival.TeamAnnounce.StartAnnounce);
    }

    private void OnRequireAnnounceOwner()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B16:
        return;

    B12:
        UnresolvedCall();
    }

    private void RemoveListener()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B12;
        if (x19 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        if (ArmCondition.NE) goto B13;
        TailCall(Unresolved);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void ResetTexts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(TeamAnnounce.RoomType roomType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void StartAnnounce()
    {
        // Generated implementations: 3, 104 bytes total.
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
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;
        if (x8 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B79;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B15;

    B79:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B40;

    B81:
        CallIndirect(x9);
        if (x0 == 0) goto B40;

    B20:

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x21 == 0) goto B61;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x8 == 0) goto B62;
        // cmp w22, w9
        if (ArmCondition.GE) goto B41;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B63;
        CallIndirect(x10);
        if (x21 != 0) goto B21;

    B40:
        UnresolvedCall();
        goto B65;

    B41:
        if (x22 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x21 != 0) goto B66;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x20 == 0) goto B60;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        CheerfulCarnival.TeamAnnounce.GetValidTextSize(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B59:
        return;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B42;
        goto B49;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateVisible(bool isVisible)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x22 == 0) goto B9;
        // cmp w20, #0
        _ = UnityEngine.CanvasGroup.alpha;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B9:
        UnresolvedCall();
    }

}
