// Sekai.ScreenLayerMusicScoreMakerLoadPresenter
namespace Sekai;

class ScreenLayerMusicScoreMakerLoadPresenter
{
    public ScreenLayerMusicScoreMakerLoadPresenter(ScreenLayerMusicScoreMakerLoadView view)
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
        CallConstructor<ScreenLayerMusicScoreMakerLoadModel>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        if (x20 != 0) goto B9;
        goto B11;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x20 == 0) goto B11;

    B9:
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B11;
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);

    B11:
        UnresolvedCall();
    }

    private UniTask ApplyCategoryAsync(Defines.CategoryType categoryType, CancellationToken ct)
    {
        // Async MoveNext: 3456 bytes, 216 blocks, 88 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadPresenter.GetOrCreateCategoryAsync x1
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
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        return;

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
        ScreenLayerMusicScoreMakerLoadPresenter.ClearBackUIScreenOverride(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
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
        if (x20 == 0) goto B7;
        if (x9 == 0) goto B5;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;
        goto B5;

    B19:
        goto B6;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B28;
        UI.GenericTabList<object, object>.Dispose(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x0 == 0) goto B28;
        UI.UITextureLoader.Unload(/* … */);
        return;

    B28:
        UnresolvedCall();
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1112 bytes, 65 blocks, 29 conditional branches.
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadPresenter.ClearBackUIScreenOverride x1
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadPresenter.OnBackBeforeContentAsync x1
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
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadModel.GetDefaultContentType x1
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadView.CreateCategory x1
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
        // Async call: Sekai.ScreenLayerMusicScoreMakerLoadPresenter.GetOrCreateCategoryAsync x1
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
        ScreenLayerMusicScoreMakerLoadPresenter.ConvertIndexToCategory(/* … */);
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

    public void SetupCategoryTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicScoreMakerLoadView.SetupCategoryTab);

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
