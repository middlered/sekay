// Sekai.Core.Setup3DUtility.CameraFactory
namespace Sekai.Core.Setup3DUtility;

class CameraFactory
{
    public static GameObject SetupCameraDecoration(Camera targetCamera, int mvId)
    {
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLiveCameraDecorationModelName(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B10:
        if (w8 == 0) goto B24;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        CameraDecoration.Setup(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B24:
        UnresolvedCall();
        goto B11;

    B25:
        UnresolvedCall();
    }

    public static MeshFlareParaController SetupMeshFlarePara(Camera targetCamera, int mvId)
    {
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

    B2:
        Core.MVDataLoader.LoadMeshFlareParaTexData(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B10:
        if (w8 == 0) goto B25;

    B11:

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        return Result();

    B14:
        if (x21 == 0) goto B47;
        if (w8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B17:
        if (w8 == 0) goto B28;

    B18:
        System.String.Concat(/* … */);
        Core.MVDataLoader.LoadMeshFlareParaController(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B20:
        System.String.Concat(/* … */);
        if (x8 != 0) goto B7;
        goto B6;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B25:
        UnresolvedCall();
        goto B11;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B28:
        UnresolvedCall();
        goto B18;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B40;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B36:
        if (w8 == 0) goto B44;

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B38:
        if (w8 == 0) goto B46;

    B39:
        goto B12;

    B40:
        if (x21 == 0) goto B47;
        Core.MeshFlareParaController.Setup(/* … */);
        goto B13;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B46:
        UnresolvedCall();
        goto B39;

    B47:
        UnresolvedCall();
    }

}
