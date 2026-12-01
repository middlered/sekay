// Sekai.Core.GraphicsUtility
namespace Sekai.Core;

class GraphicsUtility
{
    static GraphicsUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public GraphicsUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static SekaiAmbientLight CreateAmbientLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiCharacterAmbientLight CreateCharacterAmbientLight(int id, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public static SekaiCharacterRimLight CreateCharacterRimLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiDirectionalLight CreateDirectionalLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiFlareLight CreateFlareLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiGlobalCharacterShadowLight CreateGlobalCharacterShadowLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiGlobalSettings CreateGlobalSettings(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static SekaiGlobalSpotLight CreateGlobalSpotLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static RenderStagePointLight CreateStagePointLight(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        Core.GraphicsUtility.LoadObject(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private static GameObject LoadObject(string path, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        TailCall(CP.GameObjectUtility.Instantiate);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        goto B9;
    }

}
