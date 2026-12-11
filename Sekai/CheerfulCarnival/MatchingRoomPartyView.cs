// Sekai.CheerfulCarnival.MatchingRoomPartyView
namespace Sekai.CheerfulCarnival;

class MatchingRoomPartyView
{
    public MatchingRoomPartyView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeToFinalConfitm()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo);
    }

    public void ChangeToPartyMatching()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo);
    }

    public void ChangeToVsMatching()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo);
    }

    private void ContentSizeTo(MatchingRoomPartyView.CellViewMode mode, float duration, Action onFinished)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B27;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B25;
        if (w21 != 0) goto B29;
        if (x0 != 0) goto B30;
        goto B12;

    B25:
        if (x0 != 0) goto B30;
        goto B12;

    B27:
        if (x0 != 0) goto B30;
        goto B12;

    B29:
        if (x0 == 0) goto B12;

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B16;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x8);

    B16:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B21:
        UnresolvedCall();
    }

    public void DetachAllMoviePlayers()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void EnterAnimation()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.PlayScreenInTween(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void ExitAnimation()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.PlayScreenOutTween(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void HideDifficulty()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        MultiLivePlayerCellBase.HideSelectDifficulty(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void HideFinalConfirmView(bool isAnimation = false)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

    public void HideLiveBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void HideMatchingView(bool isAnimation = false)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

    public void HideReady()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        MultiLivePlayerCellBase.HideReady(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Initialize()
    {
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B18;
        if (x9 == 0) goto B17;
        // cmp w20, w10
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w20, w9
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x8 == 0) goto B17;
        // cmp w20, w9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B17;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x8 == 0) goto B17;
        // cmp w20, w9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B17;
        MultiLiveFinalConfirmationPlayerCell.SetPreparingReferenceTween(/* … */);
        if (x8 != 0) goto B2;

    B17:
        UnresolvedCall();

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void KillSizeTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    public void MoveTo(Vector2 pos, float duration, Action onFinished)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        // cmp x9, x8

    B12:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B13:
        UnresolvedCall();
    }

    private void PlayFinalConfirmMemorialAnimation()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveFinalConfirmationPlayerCell.PlayMemorialAnimation(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public UniTask ReturnAllMoviePlayers()
    {
        // Async MoveNext: 1032 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.ImageCoverMoviePlayerContainer.ReturnAll x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetFinalConfirmPartyInfo(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:
        UnresolvedCall();
        CallConstructor<MultiLiveFinalConfirmationPlayerCell.ViewData>(/* … */);
        if (x23 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmp x24, x8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B6;

    B10:
        if (x21 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B13:
        // cmp w8, w9
        if (ArmCondition.HS) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B34;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B34;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #0xc
        if (x8 == 0) goto B34;
        // cmp w23, w9
        if (ArmCondition.HS) goto B36;
        if (x0 == 0) goto B34;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B13;
        if (x9 != 0) goto B26;
        goto B34;

    B25:
        if (x9 == 0) goto B34;

    B26:

    B27:
        // cmp w23, w8
        if (ArmCondition.GE) goto B35;
        // cmp w23, w8
        if (ArmCondition.HS) goto B36;
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w23, w9
        if (ArmCondition.HS) goto B36;
        if (x0 == 0) goto B34;
        MultiLiveFinalConfirmationPlayerCell.Setup(/* … */);
        if (x9 != 0) goto B27;

    B34:
        UnresolvedCall();

    B35:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupDifficulty(string userId, bool isSelected, string difficulty)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x21 == 0) goto B10;
        MultiLiveFinalConfirmationPlayerCell.SetupSelectDifficulty(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupMoviePlayerContainer(ImageCoverMoviePlayerContainer container)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B7;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        ImageCoverMoviePlayerContainer.Setup(/* … */);
        if (x8 == 0) goto B14;

    B11:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B14;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);
        if (x8 != 0) goto B11;

    B14:
        UnresolvedCall();
    }

    public void SetupReady(string userId, bool isReady)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x20 == 0) goto B10;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowDifficulty()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        MultiLiveFinalConfirmationPlayerCell.ShowSelectDifficulty(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ShowFinalConfirmView(bool isAnimation = false)
    {
        if (x8 == 0) goto B4;

    B9:
        // cmp x21, x9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B4;
        MultiLiveFinalConfirmationPlayerCell.PlayMemorialAnimation(/* … */);
        if (x8 != 0) goto B9;

    B4:
        UnresolvedCall();

    B12:
        if ((w20 & (1UL << 0)) == 0) goto B2;
        UnresolvedCall();
        CheerfulCarnival.MatchingRoomPartyView.UpdateStampPosition(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_alpha);
    }

    public void ShowLiveBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B30;

    B28:
        UnityEngine.GameObject.SetActive(/* … */);
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView(/* … */);

    B29:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;

    B30:
        if (x19 == 0) goto B12;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x19 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B28;

    B12:
        UnresolvedCall();

    B13:
        return;
    }

    public void ShowLiveBonus(Dictionary<string, Player> players)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        if (x21 == 0) goto B16;
        // cmp w8, #1
        if (x19 == 0) goto B17;
        if (ArmCondition.LT) goto B22;
        goto B2;

    B41:
        UnityEngine.GameObject.SetActive(/* … */);
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView(/* … */);

    B42:
        // cmp w23, w8
        if (ArmCondition.GE) goto B22;

    B2:
        if (x20 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B41;

    B16:
        UnresolvedCall();

    B17:
        if (ArmCondition.LT) goto B22;

    B19:
        if (x8 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        // cmp w19, w8
        if (ArmCondition.LT) goto B19;

    B22:
        return;
    }

    public void ShowLiveBonusPresent(MasterBoostPresent masterBoostPresent, Action<string, MasterBoostPresent> presentCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B16:
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.ShowPresentButton(/* … */);

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;

    B7:
        if (x25 == 0) goto B12;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B12:
        UnresolvedCall();

    B13:
        return;
    }

    public void ShowMatchingView(bool isAnimation = false)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        UnresolvedCall();
        CheerfulCarnival.MatchingRoomPartyView.UpdateStampPosition(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B4:
        UnresolvedCall();
    }

    public void ShowReady()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask StopFinalConfirmMoviePlaybackAsync()
    {
        // Async MoveNext: 1164 bytes, 80 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MultiLiveFinalConfirmationPlayerCell.StopMemorialAnimationAsync x2
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateLiveBonus(string userId, LiveBonusInfo lbInfo)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B7:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay.UpdateView(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateMoviePlayers(List<PlayerInfo> partyMembers)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B67;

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
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B33;
        // cmp w8, #1
        if (x21 == 0) goto B13;
        if (ArmCondition.LT) goto B17;
        goto B11;

    B10:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B10;

    B13:
        if (ArmCondition.LT) goto B17;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        // cmp w22, w8
        if (ArmCondition.LT) goto B15;

    B17:
        if (x8 == 0) goto B33;
        goto B21;

    B19:
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);

    B20:
        if (x8 == 0) goto B33;

    B21:
        // cmp w22, w9
        if (ArmCondition.GE) goto B34;
        if (x8 == 0) goto B33;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        // cmp w22, w8
        if (ArmCondition.GE) goto B29;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Inequality(/* … */);
        if (w8 != 0) goto B30;
        goto B20;

    B27:
        if (x21 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B25;

    B29:
        if (w8 == 0) goto B20;

    B30:
        if (x8 == 0) goto B33;
        // cmp w22, w9
        if (ArmCondition.HS) goto B72;
        if (x0 != 0) goto B19;

    B33:
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B33;
        ImageCoverMoviePlayerContainer.ReturnInactive(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B67;
        goto B39;

    B37:
        _ = MultiLiveMatchingRoomPlayerCell.MoviePlayerData;
        MultiLiveMatchingRoomPlayerCell.PlayMemorialMovie(/* … */);

    B38:
        // cmp x9, x8
        if (ArmCondition.GE) goto B67;

    B39:
        if (x8 == 0) goto B33;
        // cmp x21, x8
        if (ArmCondition.GE) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x8 == 0) goto B33;
        // cmp x21, x9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B33;
        _ = MultiLiveMatchingRoomPlayerCell.ShouldPlayMemorialAnimation;
        if ((w0 & (1UL << 0)) == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        // cmp x21, x9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B33;
        _ = MultiLiveMatchingRoomPlayerCell.CardImage;
        if (x22 == 0) goto B33;
        ImageCoverMoviePlayerContainer.RentCoverPlayer(/* … */);
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B33;
        // cmp x21, x9
        if (ArmCondition.HS) goto B72;
        if (x21 != 0) goto B37;
        goto B33;

    B55:
        if (x8 == 0) goto B33;
        // cmp x21, x9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B33;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayerAndRestoreCover(/* … */);
        goto B38;

    B59:
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B61:
        if (w8 == 0) goto B70;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.LogUtility.LogError(/* … */);

    B67:
        return;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B72:
        UnresolvedCall();

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public void UpdatePlayerStatus(string userId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x19 == 0) goto B10;
        MultiLiveMatchingRoomPlayerCell.UpdatePlayerStatus(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void UpdateStampPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if (w8 == 0) goto B54;

    B51:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;
        goto B26;

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B54:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B25;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B9:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.HS) goto B37;
        ScreenLayerStamp.RegisterRect(/* … */);
        goto B12;

    B21:
        goto B24;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B28;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B27;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B35;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        // cmp w9, w8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateView(List<PlayerInfo> partyMembers, bool updateStampPosition = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (x8 == 0) goto B17;
        // cmp w22, w9
        if (ArmCondition.HS) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        MultiLiveMatchingRoomPlayerCell.SetupCheerfulCarnival(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        if (x8 != 0) goto B12;
        goto B17;

    B11:
        if (x8 == 0) goto B17;

    B12:

    B13:
        // cmp w22, w9
        if (ArmCondition.GE) goto B23;
        // cmp w22, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B17;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x8 != 0) goto B13;

    B17:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CheerfulCarnival.MatchingRoomPartyView.SetFinalConfirmPartyInfo(/* … */);
        CheerfulCarnival.MatchingRoomPartyView.UpdateMoviePlayers(/* … */);
        if (w20 == 0) goto B20;
        CheerfulCarnival.MatchingRoomPartyView.UpdateStampPosition(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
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

}
