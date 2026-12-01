// Sekai.Scripts.Mysekai.Site.DoorTransitionerManager
namespace Sekai.Scripts.Mysekai.Site;

class DoorTransitionerManager
{
    public DoorTransitionerManager()
    {
        TailCall(System.Object..ctor);
    }

    public static void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public static DoorTransitioner GetTransitioner()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static UniTask Init()
    {
        // Async MoveNext: 1756 bytes, 92 blocks, 36 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: Sekai.ScreenManager.GetLayerObject x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsInitialized()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_IsInitialized(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
