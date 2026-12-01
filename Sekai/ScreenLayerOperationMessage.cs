// Sekai.ScreenLayerOperationMessage
namespace Sekai;

class ScreenLayerOperationMessage
{
    public ScreenLayerOperationMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Finish()
    {
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void LoadCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B14;

    B12:
        if (x0 != 0) goto B15;
        goto B10;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B12;

    B14:
        UnresolvedCall();
        if (x21 == 0) goto B10;

    B15:
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayer.ScreenBootDone(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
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
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SaveCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B11;

    B8:
        if (x0 == 0) goto B6;

    B9:
        TailCall(Sekai.UserDataManager.AddTemporaryCache);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

    private void SetLoop(int loopCount)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp w21, #0
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 != 0) goto B7;
        goto B8;

    B6:
        if (x20 == 0) goto B8;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void Setup(string message, ScreenLayerOperationMessage.ViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B18;
        // cmp w9, w21
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B13;
        // cmp x9, x8
        if (x0 != 0) goto B14;
        goto B18;

    B13:
        if (x0 == 0) goto B18;

    B14:
        CallIndirect(x9);
        if (x20 == 0) goto B18;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B18;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Unresolved);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void Setup(string message, int loopCount, ScreenLayerOperationMessage.ViewType viewType)
    {
        ScreenLayerOperationMessage.LoadCache(/* … */);
        ScreenLayerOperationMessage.Setup(/* … */);
        if (x22 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, w21
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B12;
        goto B6;

    B5:
        if (x0 == 0) goto B12;

    B6:
        UnresolvedCall();
        ScreenLayerOperationMessage.SetLoop(/* … */);
        ScreenLayerOperationMessage.SaveCache(/* … */);
        if (x8 == 0) goto B12;
        // cmp w8, #1
        // ccmp w22, #0, #0, ge
        if (ArmCondition.LE) goto B9;
        return;

    B9:
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private IEnumerator ShowTimer(float time)
    {
        // Generated implementations: 6, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_IsActive()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public string get_Message()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
