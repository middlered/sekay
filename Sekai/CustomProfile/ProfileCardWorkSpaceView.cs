// Sekai.CustomProfile.ProfileCardWorkSpaceView
namespace Sekai.CustomProfile;

class ProfileCardWorkSpaceView
{
    public ProfileCardWorkSpaceView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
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
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x20 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x19 == 0) goto B45;
        TailCall(System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue);

    B45:
        UnresolvedCall();
    }

    public void DisableRotationLine()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void EnableRotationLine(Vector3 centerPosition, Quaternion rotation)
    {
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_rotation);

    B9:
        UnresolvedCall();
    }

    private IEnumerator PlayLockAlphaCoroutine(ProfileContentViewBase content, CustomImage lockImage, Action onFinished)
    {
        // Generated implementations: 6, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SafePlayLockAlphaAnimation(ProfileContentViewBase content)
    {
        // Generated implementations: 1, 120 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (x22 == 0) goto B20;
        // cmp w8, #0
        if (ArmCondition.GT) goto B8;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        if (x20 == 0) goto B20;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CustomProfile.ProfileCardWorkSpaceView.PlayLockAlphaCoroutine(/* … */);
        if (x22 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void SetActiveHorizontalLine(bool active)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetActiveNoPlaceText(bool active)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetActiveVerticalLine(bool active)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void StopLockAlphaAnimation()
    {
        return;
    }

    public void UpdateHorizontalLine(Vector3 centerPosition)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public void UpdateVericalLine(Vector3 centerPosition)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public bool get_IsActiveSnapHorizontalLine()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public bool get_IsActiveSnapRotationLine()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public bool get_IsActiveSnapVerticalLine()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

}
