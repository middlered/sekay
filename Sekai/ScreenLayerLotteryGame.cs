// Sekai.ScreenLayerLotteryGame
namespace Sekai;

class ScreenLayerLotteryGame
{
    public ScreenLayerLotteryGame()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeState(ScreenLayerLotteryGame.StateType to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public PerformanceRootAccessor DuplicatePerformanceRoot(Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 3772 bytes, 274 blocks, 95 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleLoader.GetFullAssetName x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.AssetManager.LoadAssetBundle<object> x3
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.LotteryGame.LotteryGameUtility.GetMasterOmikujiGroupOf x1
        // Async call: Sekai.LotteryGame.LotteryGameUtility.GetMasterRewardOf x1
        // Async call: Sekai.LotteryGame.LotteryResultView.Setup x1
        // Async call: Sekai.LotteryGame.PerformanceRootAccessor.Setup x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.op_Inequality x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Inequality x4
        // Async call: UnityEngine.UI.Image.set_sprite x3
        // Generated implementations: 4, 3808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        LotteryGame.LotteryGameUtility.GetMasterOmikujiGroupOf(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B29:
        if (w9 == 0) goto B33;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B20;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B12:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        LotteryGame.LotteryResultView.Teardown(/* … */);
        if (w9 != 0) goto B30;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.Destroy(/* … */);

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        TailCall(Sekai.ScreenManager.AddScreen);

    B26:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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

    B2:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        _ = ScreenLayerLotteryGame.ResultViewStartPosition;
        if (x20 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LotteryGame.ControlableState>(/* … */);
        if (x21 == 0) goto B21;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<LotteryGame.PerformanceState>(/* … */);
        if (x21 == 0) goto B21;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<LotteryGame.DrawState>(/* … */);
        if (x21 == 0) goto B21;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<LotteryGame.ResultState>(/* … */);
        if (x21 == 0) goto B21;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B21;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public ControlObject get_BoxController()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomButton get_CameraButton()
    {
        return Result();
    }

    public CanvasGroup get_CanvasGroup()
    {
        return Result();
    }

    public ControlObject get_DrawController()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomButton get_OkButton()
    {
        return Result();
    }

    public Animator get_PerformanceAnimator()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public LotteryResultView get_ResultView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector2 get_ResultViewStartPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (x8 != 0) goto B8;
        goto B17;

    B7:
        if (x8 == 0) goto B17;

    B8:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B17;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B17;
        _ = UnityEngine.RectTransform.sizeDelta;
        return Result();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B17:
        UnresolvedCall();
    }

    public ScreenShotEffect get_ScreenShotEffect()
    {
        return Result();
    }

    public PointerHandler get_SkipHandler()
    {
        return Result();
    }

}
