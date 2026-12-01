// Sekai.CustomProfile.GyroLight
namespace Sekai.CustomProfile;

class GyroLight
{
    public GyroLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTaskVoid DelaySetupAsync()
    {
        // Async MoveNext: 840 bytes, 49 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Core.XR.SekaiXRManager.GetLocalRotation x1
        // Generated implementations: 2, 852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private Quaternion GetRotation()
    {
        TailCall(Sekai.Core.XR.SekaiXRManager.GetLocalRotation);
    }

    private void OnDisable()
    {
        TailCall(Sekai.Core.XR.SekaiXRManager.Unload);
    }

    private void OnEnable()
    {
        UnityEngine.XR.InputTracking.Recenter(/* … */);
        Core.XR.SekaiXRManager.Load(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        Core.XR.SekaiXRManager.GetLocalRotation(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B12:
        return;
    }

}
