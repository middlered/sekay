// Sekai.Rendering.ProFlareAtlas
namespace Sekai.Rendering;

class ProFlareAtlas
{
    public ProFlareAtlas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateElementNameList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B10;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        // cmp x21, x9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
