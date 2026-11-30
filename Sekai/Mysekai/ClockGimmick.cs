// Sekai.Mysekai.ClockGimmick
namespace Sekai.Mysekai;

class ClockGimmick
{
    public ClockGimmick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B5:
        Mysekai.ClockGimmick.SetupClockTime(/* … */);
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;
        goto B5;
    }

    private void CheckAndTriggerAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B3;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Now;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B3;
        // cmp w8, w20
        if (ArmCondition.NE) goto B15;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B3;

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.Animator.SetTrigger(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupClockTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Now;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localEulerAngles(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void Update()
    {
        Mysekai.ClockGimmick.SetupClockTime(/* … */);
        TailCall(Sekai.Mysekai.ClockGimmick.CheckAndTriggerAnimation);
    }

}
