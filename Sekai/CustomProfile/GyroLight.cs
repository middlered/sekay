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
        // Async MoveNext: 896 bytes, 52 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Core.XR.SekaiXRManager.GetLocalRotation x1
        // Generated implementations: 2, 908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B12;
        Core.XR.SekaiXRManager.GetLocalRotation(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B12:
        return;
    }

}
