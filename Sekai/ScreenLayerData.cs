// Sekai.ScreenLayerData
namespace Sekai;

class ScreenLayerData
{
    public ScreenLayerData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public GameObject LoadScreenLayerPrefab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        TailCall(UnityEngine.Resources.Load<object>);
    }

}
