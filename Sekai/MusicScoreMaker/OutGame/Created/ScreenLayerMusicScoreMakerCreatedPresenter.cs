// Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter
namespace Sekai.MusicScoreMaker.OutGame.Created;

class ScreenLayerMusicScoreMakerCreatedPresenter
{
    public ScreenLayerMusicScoreMakerCreatedPresenter(ScreenLayerMusicScoreMakerCreatedView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedModel>(/* … */);
        TailCall(Unresolved);
    }

    private UniTask ApplyCategoryAsync(Defines.CategoryType categoryType, CancellationToken ct)
    {
        // Async MoveNext: 3456 bytes, 216 blocks, 88 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.GetOrCreateCategoryAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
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
        // Async MoveNext: 2480 bytes, 160 blocks, 63 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.ContentNavigationData..ctor x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedModel.GetDefaultContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedView.CreateCategory x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoBootData..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Exception..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2492 bytes total.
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

    private Defines.CategoryType ConvertIndexToCategory(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w20
        if (ArmCondition.LE) goto B8;
        if (x8 != 0) goto B14;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B7;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B14;
        goto B7;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        goto B11;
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

    B2:
        MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ClearBackUIScreenOverride(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (x9 == 0) goto B4;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;
        goto B4;

    B23:
        goto B5;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B32;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose(/* … */);
        if (x0 == 0) goto B32;
        UI.GenericTabList<object, object>.Dispose(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        return;

    B32:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1112 bytes, 65 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ClearBackUIScreenOverride x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.OnBackBeforeContentAsync x1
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
        // Async MoveNext: 1272 bytes, 77 blocks, 30 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedModel.GetDefaultContentType x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedView.CreateCategory x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Generated implementations: 2, 1364 bytes total.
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

    public UniTask<bool> OnBackBeforeContentAsync()
    {
        // Async MoveNext: 1944 bytes, 111 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.GetOrCreateCategoryAsync x1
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

    private void OnCategorySelectedIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ConvertIndexToCategory(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.Threading.CancellationToken.None;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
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
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.ClearBackUIScreenOverride x1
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

    public UniTask PlayInAnimationAsync(CancellationToken ct)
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

    public UniTask ResumeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1928 bytes, 120 blocks, 52 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.SetOnBackUIScreenOverride x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Generated implementations: 2, 1940 bytes total.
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

    public void SetOnBackUIScreenOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        if (x8 == 0) goto B6;
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);

    B6:
        UnresolvedCall();
    }

    public void SetupCategoryTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedPresenter.SetOnBackUIScreenOverride(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedView.SetupCategoryTab);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowHeaderAsync(CancellationToken ct)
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

    public void ShowHeaderImmediate()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
