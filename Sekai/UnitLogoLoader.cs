// Sekai.UnitLogoLoader
namespace Sekai;

class UnitLogoLoader
{
    static UnitLogoLoader()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UnitLogoLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UnitLogoLoader.LoadForRuntime);

    B2:
        return;
    }

    private static string GetSOutlinePath(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Load(UnitType unit, UnitLogoLoader.Size size = (UnitLogoLoader.Size)0, UnitLogoLoader.Shape shape = (UnitLogoLoader.Shape)0)
    {
        TailCall(Sekai.UnitLogoLoader.LoadForRuntime);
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnitLogoLoader.GetSOutlinePath(/* … */);
        if (x22 != 0) goto B22;
        goto B26;

    B17:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B20;
        if (w8 != 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        goto B21;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();

    B21:
        System.String.Format(/* … */);
        if (x22 == 0) goto B26;

    B22:
        AssetManager.LoadResource<object>(/* … */);
        if (x21 == 0) goto B26;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B24:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        return;

    B26:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UnitLogoLoader.LoadForRuntime);

    B2:
        return;
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public UnitLogoLoader.Shape get_LogoShape()
    {
        return Result();
    }

    public UnitLogoLoader.Size get_LogoSize()
    {
        return Result();
    }

    public RawImage get_TargetImage()
    {
        return Result();
    }

    public UnitLogoLoader.LoadTiming get_Timing()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public void set_LogoShape(UnitLogoLoader.Shape value)
    {
        return;
    }

    public void set_LogoSize(UnitLogoLoader.Size value)
    {
        return;
    }

    public void set_Timing(UnitLogoLoader.LoadTiming value)
    {
        return;
    }

    public void set_UnitType(UnitType value)
    {
        return;
    }

}
