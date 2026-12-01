// Sekai.SpineUtility
namespace Sekai;

class SpineUtility
{
    public static bool IsV2SpineModel(int character2dId, int costumeGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SpineUtility.IsV2SpineModel);

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsV2SpineModel(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B6:
        if (x19 == 0) goto B8;
        TailCall(System.String.StartsWith);

    B8:
        UnresolvedCall();
    }

}
