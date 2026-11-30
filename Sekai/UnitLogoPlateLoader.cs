// Sekai.UnitLogoPlateLoader
namespace Sekai;

class UnitLogoPlateLoader
{
    public UnitLogoPlateLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static string GetPath(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

    public void Load(UnitType unit)
    {
        TailCall(Sekai.UnitLogoPlateLoader.LoadForRuntime);
    }

    private void LoadForRuntime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B16;
        AssetManager.LoadResource<object>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public RawImage get_TargetImage()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public void set_UnitType(UnitType value)
    {
        return;
    }

}
