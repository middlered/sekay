// Sekai.MultiLiveMatchingRoomPlayerCell
namespace Sekai;

class MultiLiveMatchingRoomPlayerCell
{
    public MultiLiveMatchingRoomPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DetachMoviePlayer()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.Detach);

    B2:
        return;
    }

    public void DetachMoviePlayerAndRestoreCover()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.DetachAndRestoreCover);

    B2:
        return;
    }

    public void Empty(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MultiLivePlayerCellCommonInfo.Empty(/* … */);
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B11;
        UIPartsDifficultyReadyInfo.Hide(/* … */);
        if (x0 == 0) goto B11;
        UIPartsMultiLiveDifficulty.Hide(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MultiLivePlayerCellBase.SetupFrame);

    B11:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void PlayMemorialMovie(CardMemorialImageCoverMoviePlayer coverPlayer, CardMemorialMoviePlayerData movieData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        CardMemorialImageCoverMoviePlayer.IsPlayRequestInProgress(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = System.Threading.CancellationTokenSource.Token;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.Play);

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public void PlayScreenInTween(float delay)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(CP.SystemUtility.DelayCall);
    }

    public void PlayScreenOutTween(float delay)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(CP.SystemUtility.DelayCall);
    }

    private void SetActiveIndexColor(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetIndexColor(int Index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetPreparingReferenceTween(TweenBase reference)
    {
        return;
    }

    public void Setup(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        MultiLive.PlayerInfo.PlayerEquals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x0 == 0) goto B42;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        if (x0 != 0) goto B9;
        goto B42;

    B50:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        if (x0 == 0) goto B42;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        goto B33;

    B13:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        _ = MultiLive.MultiLiveRoomMatchingController.Exist;
        if (w0 == 0) goto B27;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B27;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #0xe
        UnityEngine.GameObject.SetActive(/* … */);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        goto B48;

    B27:
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B32;
        goto B42;

    B47:

    B48:
        if (x22 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;

    B32:

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B54;

    B52:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x20 != 0) goto B55;
        goto B42;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B54:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x20 == 0) goto B42;

    B55:
        CallIndirect(x9);
        if (x8 == 0) goto B57;
        return;

    B57:
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        return;

    B42:
        UnresolvedCall();
    }

    public void SetupCheerfulCarnival(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        MultiLive.PlayerInfo.PlayerEquals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B24;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        goto B31;

    B34:

    B31:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        System.String.op_Inequality(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (w22 == 0) goto B11;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        MultiLiveMatchingRoomPlayerCell.UpdatePlayerStatus(/* … */);
        if (x0 == 0) goto B24;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 != 0) goto B35;
        goto B24;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B24;

    B35:
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsDifficultyReadyInfo.Hide(/* … */);
        if (x0 == 0) goto B24;
        UIPartsMultiLiveDifficulty.Hide(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B40;
        return;

    B40:
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    public override void SetupReady(bool isReady)
    {
        if (x0 == 0) goto B3;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override void ShowReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        System.String.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B21:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Hide);

    B8:
        UnresolvedCall();
    }

    public UniTask StopMoviePlayerAsync()
    {
        // Async MoveNext: 992 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Generated implementations: 2, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdatePlayerStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B12:
        if (x8 != 0) goto B6;
        goto B9;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #0xf
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public CustomImage get_CardImage()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public RectTransform get_CardTransform()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public RectTransform get_CardViewTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public CardMemorialImageCoverMoviePlayer get_CoverMoviePlayer()
    {
        return Result();
    }

    public CardMemorialMoviePlayerData get_MoviePlayerData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public RectTransform get_MoviePlayerParent()
    {
        return Result();
    }

    public MultilivePlayerCellOverlay get_Overlay()
    {
        return Result();
    }

    public bool get_ShouldPlayMemorialAnimation()
    {
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B8;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public RectTransform get_StampRect()
    {
        return Result();
    }

    public RectTransform get_Transform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        return Result();
    }

    public void set_StampRect(RectTransform value)
    {
        TailCall(Unresolved);
    }

}
