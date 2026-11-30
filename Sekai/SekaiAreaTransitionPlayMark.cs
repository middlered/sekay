// Sekai.SekaiAreaTransitionPlayMark
namespace Sekai;

class SekaiAreaTransitionPlayMark
{
    public SekaiAreaTransitionPlayMark()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void OnFinishedPlayMarkStandBy(TweenBase ts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        AreaUtility.IsLimitedArea(/* … */);
        // cmp w0, #0
        SekaiAreaTransitionPlayMark.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.OutGameController.PlayAreaBGM);

    B16:
        UnresolvedCall();
    }

    public void Play(SekaiAreaTransitionPlayMark.Mode mode, Action onFinished)
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B15;
        TailJumpIndirect(x10);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        return;
    }

    private UniTask PlayCore(Action onFinished, bool enablePlayMark)
    {
        // Async MoveNext: 2580 bytes, 168 blocks, 73 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 4, 2656 bytes total.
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

    public void Setup()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B6:
        UnresolvedCall();
    }

    private UniTask StandByCore(Action onFinished, bool enablePlayMark)
    {
        // Async MoveNext: 796 bytes, 48 blocks, 17 conditional branches.
        // Async call: Sekai.TweenBase.SetCallback x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Transform.set_localScale x1
        // Generated implementations: 2, 808 bytes total.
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

    public Action get_OnAllFinished()
    {
        return Result();
    }

    public void set_OnAllFinished(Action value)
    {
        TailCall(Unresolved);
    }

}
