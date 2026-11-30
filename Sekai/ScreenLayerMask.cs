// Sekai.ScreenLayerMask
namespace Sekai;

class ScreenLayerMask
{
    public ScreenLayerMask()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.ScreenLayerMask.UpdateMaterial);
    }

    public void UpdateMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateMaterial(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public float get_Weight()
    {
        return Result();
    }

    public void set_Weight(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
    }

}
