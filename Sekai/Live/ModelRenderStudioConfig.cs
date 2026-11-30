// Sekai.Live.ModelRenderStudioConfig
namespace Sekai.Live;

class ModelRenderStudioConfig
{
    public ModelRenderStudioConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public ModelRenderStudioConfig.CameraSettingData GetCameraSettings(Model3DViewerType viewerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #8
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        return Result();
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
        return Result();
        return Result();
        return Result();
    }

}
