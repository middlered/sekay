// Sekai.Live.ModelRenderStudioConfig
namespace Sekai.Live;

class ModelRenderStudioConfig
{
    public ModelRenderStudioConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.OrthographicCameraData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.OrthographicCameraData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.PerspectiveCameraData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.PerspectiveCameraData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.PerspectiveCameraData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.ModelRenderStudioConfig.PerspectiveCameraData>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public ModelRenderStudioConfig.CameraSettingData GetCameraSettings(Model3DViewerType viewerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w20, #3
        if (ArmCondition.LE) goto B15;
        // cmp w8, #4
        if (ArmCondition.HS) goto B20;
        return Result();

    B15:
        // cmp w8, #2
        if (ArmCondition.LO) goto B19;
        if (w20 == 0) goto B22;
        // cmp w20, #3
        if (ArmCondition.NE) goto B23;
        return Result();

    B19:
        return Result();

    B20:
        // cmp w20, #4
        if (ArmCondition.NE) goto B23;
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

}
