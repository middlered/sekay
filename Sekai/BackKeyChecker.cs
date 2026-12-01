// Sekai.BackKeyChecker
namespace Sekai;

class BackKeyChecker
{
    public BackKeyChecker()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.height;
        TailCall(System.Object..ctor);
    }

    public void Check()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.InputManager.CheckAndResetIntervalTime);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void ExecuteBackKey()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B16;
        goto B21;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Camera.main;
        if (x0 == 0) goto B22;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B22;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B21;

    B16:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B22;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);

    B21:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B22:
        UnresolvedCall();
    }

    public void Initialize(Action<List<RaycastResult>> onBackKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.EventSystems.EventSystem.current;
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.PointerEventData>(/* … */);
        TailCall(Unresolved);
    }

    public CustomButton get_BackButton()
    {
        return Result();
    }

    public bool get_EnableQuit()
    {
        return Result();
    }

    public void set_BackButton(CustomButton value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableQuit(bool value)
    {
        return;
    }

}
