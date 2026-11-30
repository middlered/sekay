// Sekai.LayerID
namespace Sekai;

class LayerID
{
    static LayerID()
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

    B2:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        return Result();
    }

    public static int GetFittingRoomCameraLayerMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static int GetGachaMainCameraLayerMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static int GetMVMainCameraLayerMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public static int GetMVSubCameraLayerMask()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

}
