// Sekai.Core.CameraUtility
namespace Sekai.Core;

class CameraUtility
{
    static CameraUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public CameraUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static GameObject CreateMVMainCamera(Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        TailCall(Sekai.Core.CameraUtility.CreateMainCamera);
    }

    private static GameObject CreateMainCamera(string path, Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B9:
        UnresolvedCall();
    }

    public static GameObject CreateRenderCanvas(Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate);
    }

    public static GameObject CreateSubCamera(Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static GameObject CreateVLMainCamera(Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        TailCall(Sekai.Core.CameraUtility.CreateMainCamera);
    }

    public static Camera GetFrontCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Camera.allCameras;
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.tag;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return Result();

    B15:
        // cmp w20, w8
        if (ArmCondition.HS) goto B12;
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private static GameObject LoadObject(string path, Transform parent, bool worldPoitionStays = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate);
    }

}
