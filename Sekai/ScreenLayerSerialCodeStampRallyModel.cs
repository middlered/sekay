// Sekai.ScreenLayerSerialCodeStampRallyModel
namespace Sekai;

class ScreenLayerSerialCodeStampRallyModel
{
    public ScreenLayerSerialCodeStampRallyModel(int serialCodeCampaignId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetSerialCodeCampaign(/* … */);
        UnresolvedCall();
        CallConstructor<MasterSerialCodeCampaignModel>(/* … */);
        UnresolvedCall();
        ScreenLayerSerialCodeStampRallyModel.CreateStampThumbnailDataList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void CancelTask()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

    private SerialCodeStampRallyStampThumbnailData[] CreateStampThumbnailDataList()
    {
        // Generated implementations: 3, 420 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        return Result();

    B25:
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask DownloadAssetBundle()
    {
        // Async MoveNext: 1920 bytes, 110 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 1932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ExecuteReceiveAPI()
    {
        // Async MoveNext: 1060 bytes, 57 blocks, 18 conditional branches.
        // Async call: Sekai.MasterSerialCodeCampaignModel.get_Id x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyModel.get_CancellationToken x1
        // Async call: Sekai.Service.SerialCodeCampaignService..ctor x1
        // Async call: Sekai.Service.SerialCodeCampaignService.ExecuteReceiveAPI x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int get_AlreadyReceivedStampCount()
    {
        return Result();
    }

    public Texture2D get_BackgroundEffectTexture()
    {
        return Result();
    }

    public CancellationToken get_CancellationToken()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.get_Token);

    B2:
        return Result();
    }

    public bool get_HasReceivedActionSet()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_HasReceivedArea()
    {
        return Result();
    }

    public bool get_HasReceivedCostume3D()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_IsFailedInitialize()
    {
        return Result();
    }

    public bool get_IsPreparedReceiveAnimation()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_ProcessedStampCount()
    {
        return Result();
    }

    public ReleasedActionSets[] get_ReceivedActionSets()
    {
        return Result();
    }

    public UserResource[] get_ReceivedCostume3DUserResourcesWithoutHairStyle()
    {
        return Result();
    }

    public UserResource[] get_ReceivedHairStyleUserResources()
    {
        return Result();
    }

    public MasterSerialCodeCampaignRewardModel[] get_ReceivedRewards()
    {
        return Result();
    }

    public Texture2D get_StampSheetTexture()
    {
        return Result();
    }

    public SerialCodeStampRallyStampThumbnailData[] get_StampThumbnailDataList()
    {
        return Result();
    }

    private void set_AlreadyReceivedStampCount(int value)
    {
        return;
    }

    private void set_BackgroundEffectTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

    private void set_HasReceivedArea(bool value)
    {
        return;
    }

    private void set_IsFailedInitialize(bool value)
    {
        return;
    }

    private void set_ProcessedStampCount(int value)
    {
        return;
    }

    private void set_ReceivedActionSets(ReleasedActionSets[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ReceivedCostume3DUserResourcesWithoutHairStyle(UserResource[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ReceivedHairStyleUserResources(UserResource[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ReceivedRewards(MasterSerialCodeCampaignRewardModel[] value)
    {
        TailCall(Unresolved);
    }

    private void set_StampSheetTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

}
