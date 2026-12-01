// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class ScreenLayerMysekaiHousingCompetitionBackNumberView
{
    public ScreenLayerMysekaiHousingCompetitionBackNumberView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 712 bytes, 39 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayInAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayListInAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayListOutAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayPageInAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayPageOutAnimationAsync()
    {
        // Async MoveNext: 1060 bytes, 66 blocks, 28 conditional branches.
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlaySkipListPageOutAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.PlaySkipPageOutAnimation);

    B5:
        UnresolvedCall();
    }

    public void PlaySkipTopPageInAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.PlaySkipPageInAnimation);

    B5:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.Hide(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.Hide(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.SetCurrentView(/* … */);
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B16;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B15:
        CallIndirect(x8);
        if (x19 != 0) goto B10;

    B16:
        UnresolvedCall();

    B17:
        TailJumpIndirect(x2);
    }

    private void SetCurrentView()
    {
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w9, #2
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(BackNumberViewData viewData, Action<int> onTabIndexChanged, Action<int> onShowListButtonClicked, Action<long> onProfileButtonClicked, Action<SubmitId> onEntryButtonClicked, Action onSearchSubmitButtonClicked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberViewData.LoadResource<object>(/* … */);
        if (x25 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberView.SetCurrentView);

    B9:
        UnresolvedCall();
    }

    public UniTask ShowAsync()
    {
        // Async MoveNext: 728 bytes, 42 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
