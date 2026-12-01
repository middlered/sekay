// Sekai.Ik.LookAtEyeECollabo
namespace Sekai.Ik;

class LookAtEyeECollabo
{
    public LookAtEyeECollabo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void EndLookAt(float speedLate = 1, float addTime = 0)
    {
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B5;
        TailCall(FUnit.LookAtController.LookAt);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        FUnit.EyeLookNew.Initialize(/* … */);
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        FUnit.LookAtController.LookAt(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void StartLookAt(WeakReference<GameObject> gameObject, Vector3 targetPositionOffset, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B7:
        CallIndirect(x9);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B13;
        FUnit.LookAtController.LookAt(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public override Quaternion get_EyeUvLimit()
    {
        return Result();
    }

    public override void set_EyeUvLimit(Quaternion value)
    {
        return;
    }

}
