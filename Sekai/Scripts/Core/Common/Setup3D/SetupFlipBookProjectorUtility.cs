// Sekai.Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility
namespace Sekai.Scripts.Core.Common.Setup3D;

class SetupFlipBookProjectorUtility
{
    public SetupFlipBookProjectorUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static SekaiGlobalFlipBookProjector LoadWaterCausticsProjector(Transform root, out bool success)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Scripts.Core.Common.Setup3D.WaterCausticsLoader.LoadProjectorFromAssetBundle(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Scripts.Core.Common.Setup3D.WaterCausticsLoader.LoadProjectorFromAssetBundle(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        if (x20 == 0) goto B20;
        UnityEngine.Object.set_name(/* … */);
        Core.SekaiGlobalFlipBookProjector.Setup(/* … */);

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        return Result();

    B15:
        if (x22 == 0) goto B20;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B14;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public static void ResetFlipBookProjector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive);
    }

    public static void SetupFlipBook(Dictionary<string, Object> timelineBindingObj, Transform root, bool enableFlipBookProjector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B10;
        Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.LoadWaterCausticsProjector(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w19, #0
        Core.SekaiGlobalFlipBookProjector.SetFlipBookActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return;

    B10:
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B12:
        return;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive);

    B17:
        UnresolvedCall();
    }

    public static bool get_EnableShaderKeyword()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_EnableShaderKeyword(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
