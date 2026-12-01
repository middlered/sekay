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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void OnFinishedPlayMarkStandBy(TweenBase ts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        AreaUtility.IsLimitedArea(/* … */);
        // cmp w0, #0
        SekaiAreaTransitionPlayMark.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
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
        // cmp w1, #2
        if (ArmCondition.GT) goto B22;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B2;
        // cmp w1, #2
        if (ArmCondition.NE) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B22:
        // cmp w1, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w1, #4
        if (ArmCondition.NE) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B29;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        return;
    }

    private UniTask PlayCore(Action onFinished, bool enablePlayMark)
    {
        // Async MoveNext: 2460 bytes, 159 blocks, 64 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 4, 2528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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

    public Action get_OnAllFinished()
    {
        return Result();
    }

    public void set_OnAllFinished(Action value)
    {
        TailCall(Unresolved);
    }

}
