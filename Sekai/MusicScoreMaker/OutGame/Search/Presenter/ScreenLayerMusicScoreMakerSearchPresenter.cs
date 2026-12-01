// Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter
namespace Sekai.MusicScoreMaker.OutGame.Search.Presenter;

class ScreenLayerMusicScoreMakerSearchPresenter
{
    public ScreenLayerMusicScoreMakerSearchPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private UniTask ActivateCategoryAsync(ICategoryPresenter category, Defines.CategoryType categoryType, CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel.SetCurrentCategory x1
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ApplyCategoryAsync(Defines.CategoryType categoryType, CancellationToken ct)
    {
        // Async MoveNext: 2440 bytes, 145 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ActivateCategoryAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.GetOrCreateCategoryAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.String.Format x1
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

    public UniTask ApplyCategoryAsync(CancellationToken ct)
    {
        // Async MoveNext: 1108 bytes, 62 blocks, 26 conditional branches.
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

    public UniTask ApplyCategoryWithMusicScoreAsync(string musicScoreId, CancellationToken ct)
    {
        // Async MoveNext: 2312 bytes, 147 blocks, 58 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.ContentNavigationData..ctor x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoBootData..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel.GetDefaultContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ActivateCategoryAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.CreateAndRegisterCategory x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Exception..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ClearBackUIScreenOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private ICategoryPresenter CreateAndRegisterCategory(Defines.CategoryType categoryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.GetOrCreate(/* … */);
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B8:
        return Result();

    B9:
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B11:
        if (x21 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B15:
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    public void Dispose()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        OutGameEventDispatcher.Remove<__Il2CppFullySharedGenericType>(/* … */);
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ClearBackUIScreenOverride(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (x9 == 0) goto B5;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;
        goto B5;

    B24:
        goto B6;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B29;
        MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.Dispose(/* … */);
        return;

    B29:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1112 bytes, 65 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ClearBackUIScreenOverride x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.OnBackBeforeContentAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<ICategoryPresenter> GetOrCreateCategoryAsync(Defines.CategoryType categoryType, CancellationToken ct)
    {
        // Async MoveNext: 1200 bytes, 71 blocks, 28 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel.GetDefaultContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.CreateAndRegisterCategory x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Generated implementations: 2, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public MenuScreenType GetScreenType()
    {
        return Result();
    }

    public bool GetShowingHeader()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = UnityEngine.CanvasGroup.alpha;
        // fcmp s0, #0.0
        return Result();

    B3:
        UnresolvedCall();
    }

    private void GoToBookmarkScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ClearBackUIScreenOverride(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ClearBackUIScreenOverride(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public UniTask HideHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    public void InitializeAnimation(bool isFromTop)
    {
        if (x19 == 0) goto B4;
        // cmp w1, #0
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B4:
        UnresolvedCall();
    }

    public UniTask<bool> OnBackBeforeContentAsync()
    {
        // Async MoveNext: 1944 bytes, 111 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.GetOrCreateCategoryAsync x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_None x2
        // Generated implementations: 2, 2036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    private void OnBackUIScreenOverride(bool _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnChangeCategory(Defines.CategoryType categoryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        System.Enum.IsDefined(/* … */);
        if (w0 != 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if (w0 == 0) goto B8;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.Threading.CancellationToken.None;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnScreenTitleImageVisibilityChange(ScreenTitleImageVisibilityChangeEvent data)
    {
        if (x1 == 0) goto B7;
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        // cmp w21, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x19 == 0) goto B12;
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

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask PauseAsync(CancellationToken ct)
    {
        // Async MoveNext: 1228 bytes, 81 blocks, 34 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ClearBackUIScreenOverride x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Generated implementations: 2, 1240 bytes total.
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

    public UniTask PlayInAnimationAsync(bool isFromTop, CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.PlayInAnimationAsync x1
        // Generated implementations: 2, 976 bytes total.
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

    public UniTask ResumeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1380 bytes, 86 blocks, 35 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.Resume x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Generated implementations: 2, 1392 bytes total.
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

    public UniTask SetupAsync(ScreenLayerMusicScoreMakerSearchView view, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.Setup(/* … */);
        if (x8 == 0) goto B12;
        Extensions.CanvasGroupExtensions.ShowImmediate(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        OutGameEventDispatcher.Register<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public void SetupCategoryTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel.GetCategoryInfoArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.SetupCategoryTab);

    B9:
        UnresolvedCall();
    }

    public UniTask ShowHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.View.ScreenLayerMusicScoreMakerSearchView.ShowHeaderAsync x1
        // Generated implementations: 2, 972 bytes total.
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

    public void ShowHeaderImmediate()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
