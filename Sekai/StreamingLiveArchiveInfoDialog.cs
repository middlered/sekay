// Sekai.StreamingLiveArchiveInfoDialog
namespace Sekai;

class StreamingLiveArchiveInfoDialog
{
    public StreamingLiveArchiveInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void InitializeCharacterIcon(MasterVirtualLive masterVirtualLive)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void SetDownloadSizeText(int virtualLiveId, string assetbundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveAssetBundleList(/* … */);
        if (x0 != 0) goto B20;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveAssetBundleList(/* … */);
        if (x0 == 0) goto B14;

    B20:
        if (w9 == 0) goto B24;
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadSizeStreamingLiveArchiveAssets(/* … */);
        if (x0 == 0) goto B16;

    B22:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Math.Round(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B19;

    B13:
        UI.CustomTextMesh.SetText(/* … */);

    B14:
        return;

    B24:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadSizeStreamingLiveArchiveAssets(/* … */);
        if (x0 != 0) goto B22;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B13;

    B19:
        UnresolvedCall();
    }

    public void Setup(MasterStreamingLiveArchive masterStreamingLiveArchive)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        UnresolvedCall();
        CallConstructor<StreamingLiveArchiveInfoDialog.<>c__DisplayClass4_0>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        System.String.Format(/* … */);
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B16;
        if (x8 == 0) goto B15;
        StreamingLiveArchiveInfoDialog.SetDownloadSizeText(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Year;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        StreamingLiveArchiveInfoDialog.InitializeCharacterIcon(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
