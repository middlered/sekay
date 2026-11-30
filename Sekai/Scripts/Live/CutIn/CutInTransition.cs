// Sekai.Scripts.Live.CutIn.CutInTransition
namespace Sekai.Scripts.Live.CutIn;

class CutInTransition
{
    public CutInTransition()
    {
        TailCall(System.Object..ctor);
    }

    public void ApplyMaterialProperty(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Material.SetColor(/* … */);
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Initialize()
    {
        return;
    }

    public static CutInTransition get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
