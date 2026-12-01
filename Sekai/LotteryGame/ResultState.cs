// Sekai.LotteryGame.ResultState
namespace Sekai.LotteryGame;

class ResultState
{
    public ResultState(ScreenLayerLotteryGame owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public TextureFromUIFactory CreateImageFactory(Vector2 generateImageSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 == 0) goto B23;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B21:
        if (w8 == 0) goto B24;

    B11:
        if (x19 == 0) goto B15;

    B12:
        // fcmp s0, s2
        // fcmp s1, s2
        UI.TextureFromUIFactory.Setup(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B15:
        UnresolvedCall();
    }

    private void OnClickCamera()
    {
        // Generated implementations: 2, 196 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        ScreenShotUtility.CheckPermission(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if (w21 == 0) goto B11;

    B6:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w21, #1
        if (ArmCondition.NE) goto B15;
        if (x22 == 0) goto B32;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        LotteryGame.ResultState.CreateImageFactory(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        LotteryGame.ResultState.ScreenShotAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        if (w21 != 0) goto B6;

    B11:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialog);

    B12:
        if (w8 == 0) goto B36;
        if (x1 != 0) goto B38;
        goto B24;

    B15:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B17:
        if (w8 == 0) goto B30;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(CP.LogUtility.LogError);

    B36:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B24:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B38:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionAskDialog);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B32:
        UnresolvedCall();
    }

    private void OnClickOk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B33;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B33:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B7:
        UnresolvedCall();
    }

    private void OnPostScreenShotProcess(Texture2D texture)
    {
        // Generated implementations: 3, 712 bytes total.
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
        if (x19 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenShotUtility.SaveToNativeGallery);

    B5:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    public UniTask ScreenShotAsync(TextureFromUIFactory factory, Action<Texture2D> finishCreatedTextureTask)
    {
        // Async MoveNext: 1972 bytes, 120 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ScreenLayerLotteryGame.DuplicatePerformanceRoot x1
        // Async call: Sekai.UI.TextureFromUIFactory.CreateAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 4, 2100 bytes total.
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

}
