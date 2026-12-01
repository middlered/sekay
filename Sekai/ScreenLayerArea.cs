// Sekai.ScreenLayerArea
namespace Sekai;

class ScreenLayerArea
{
    public ScreenLayerArea()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearUserHomeRefreshParam()
    {
        TailCall(Unresolved);
    }

    public bool IsSpiritArea(int areaId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B6;

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B12;

    B12:
        TailCall(System.String.op_Equality);

    B13:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ShowLoadingScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B16:
        UnresolvedCall();
    }

    private IEnumerator OnBootProcess()
    {
        // Generated implementations: 6, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.UnloadAll);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.RefreshMemoryEffect);

    B5:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFinishHomeRefreshAPI(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> core)
    {
        TailCall(Unresolved);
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

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (x0 == 0) goto B18;
        AreaController.InitComponent(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AreaUtility.GetCurrentAreaTimeType(/* … */);
        if (x21 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        AreaController.InstantiateArea(/* … */);
        if (x0 == 0) goto B18;
        AreaController.InitComponentPostProcess(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MemoryEffectController.UpdateEffect(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ReleaseLoadingScreen(/* … */);
        if (x0 == 0) goto B18;
        AreaController.StartWorld(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B18:
        UnresolvedCall();
    }

    private void OnResourceLoadError()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        return;
    }

    public void Pause()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.PauseWorld);

    B5:
        UnresolvedCall();
    }

    public void Play()
    {
        if (x0 == 0) goto B3;
        AreaController.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void PlayStart()
    {
        if (x0 == 0) goto B3;
        AreaController.StartWorld(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Resume()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.ResumeWorld);

    B5:
        UnresolvedCall();
    }

    public void SleepCharacters(float duration, float delay)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.SleepCharacters);

    B5:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B3;
        AreaController.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void WakeUpCharacters(float duration, float delay)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AreaController.WakeUpCharacters);

    B5:
        UnresolvedCall();
    }

    public void add_OnAreaStart(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public AreaController get_AreaController()
    {
        return Result();
    }

    public APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> get_UserHomeRefreshParam()
    {
        return Result();
    }

    public void remove_OnAreaStart(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void set_UserHomeRefreshParam(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> value)
    {
        TailCall(Unresolved);
    }

}
