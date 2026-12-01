// Sekai.InputManager
namespace Sekai;

class InputManager
{
    public InputManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private void Awake()
    {
        UnresolvedCall();
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void CancelLongPressCheck()
    {
        UnresolvedCall();
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public bool CheckAndResetIntervalTime(InputManager.IntervalUseType intervalType)
    {
        if (w1 == 0) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        _ = UnityEngine.Time.realtimeSinceStartup;
        return Result();
    }

    public bool CheckIntervalTime()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        return Result();
    }

    public bool EnableControledTouchCount()
    {
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        return Result();
    }

    public bool EnableTouchControl(Object source, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x19 == 0) goto B7;
        // cmp w8, w9

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void FinishControlSelectable()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private IEnumerator FlareRegularIntervalOnHoldPress()
    {
        // Generated implementations: 6, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void InitLongPressCheck()
    {
        UnresolvedCall();
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    internal bool IsControllingSelectable(Selectable selectable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Equality);
    }

    public bool IsPassedLongPressTime()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        return Result();

    B5:
        return Result();
    }

    public void RegisterTouchControl(Object source, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void ReleaseTouchControl(Object source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    public void ResetIntervalTime()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public void StartControlSelectable(Selectable controlSelectable, Action onFinished)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void StartLongPressCheck(Action onLongPress, Action onHoldPress, bool enableHoldPress)
    {
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator UpdateLongPressCheck()
    {
        // Generated implementations: 6, 532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Dictionary<Object, int> get_ControlPointerIdDict()
    {
        return Result();
    }

    public bool get_ControledSelectable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public void set_ControlPointerIdDict(Dictionary<Object, int> value)
    {
        TailCall(Unresolved);
    }

}
