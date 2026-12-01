// Sekai.Scripts.Core.Common.Setup3D.WaterCausticsLoader
namespace Sekai.Scripts.Core.Common.Setup3D;

class WaterCausticsLoader
{
    public WaterCausticsLoader()
    {
        TailCall(System.Object..ctor);
    }

    public static GameObject LoadCausticsProjectorPrefab()
    {
        TailCall(Sekai.Scripts.Core.Common.Setup3D.WaterCausticsLoader.LoadProjectorFromAssetBundle);
    }

    private static GameObject LoadProjectorFromAssetBundle()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetWaterCausticsProjectorBundleName(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

}
