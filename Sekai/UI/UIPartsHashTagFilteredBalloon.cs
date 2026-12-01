// Sekai.UI.UIPartsHashTagFilteredBalloon
namespace Sekai.UI;

class UIPartsHashTagFilteredBalloon
{
    public UIPartsHashTagFilteredBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B4:
        UnresolvedCall();
    }

    public UniTask PlayAsync()
    {
        // Async MoveNext: 1792 bytes, 98 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x2
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x2
        // Async call: UnityEngine.CanvasGroup.set_interactable x2
        // Generated implementations: 2, 1804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int[] tagIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModel(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x22 == 0) goto B19;
        if (w8 == 0) goto B20;

    B6:
        if (x21 == 0) goto B19;
        UI.UIPartsHashTag.Setup(/* … */);
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        UI.CustomTextMesh.SetActive(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B18;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B15:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B4:
        UnresolvedCall();
    }

}
