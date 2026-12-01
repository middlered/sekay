// Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedView
namespace Sekai.MusicScoreMaker.OutGame.Created;

class ScreenLayerMusicScoreMakerCreatedView
{
    public ScreenLayerMusicScoreMakerCreatedView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public ICategoryPresenter CreateCategory(Defines.CategoryType category)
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
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        System.String.Concat(/* … */);
        if (x8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        return Result();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        goto B25;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        goto B11;

    B21:
        if (x20 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        System.Enum.ToString(/* … */);
        UnityEngine.Object.set_name(/* … */);
        goto B12;

    B24:

    B25:
        System.String.Format(/* … */);
        if (x8 != 0) goto B7;
        goto B6;

    B27:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose(/* … */);
        if (x0 == 0) goto B5;
        UI.GenericTabList<object, object>.Dispose(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B5:
        UnresolvedCall();
    }

    public bool GetShowingHeader()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.CanvasGroup.alpha;
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

    public UniTask HideHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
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

    public void Pause()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 608 bytes, 32 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 620 bytes total.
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

    public void Resume()
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize);

    B4:
        UnresolvedCall();
    }

    public void SetupCategoryTab(MusicScoreMakerCreatedConfig.CategoryInfo[] categoryInfos, Action<int> onSelectCategory)
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedView.<>c__DisplayClass8_0>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B17;
        TailCall(Sekai.UI.GenericTabList<object, object>.Hide);

    B6:
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        UI.GenericTabList<object, object>.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UI.GenericTabList<object, object>.Setup(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.UI.GenericTabList<object, object>.Refresh);

    B17:
        UnresolvedCall();
    }

    public UniTask ShowHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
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
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);
    }

}
