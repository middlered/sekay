// Sekai.Service.SerialCodeCampaignService
namespace Sekai.Service;

class SerialCodeCampaignService
{
    public SerialCodeCampaignService()
    {
        TailCall(System.Object..ctor);
    }

    private UserResource[] CreateCostume3DUserResources(IReadOnlyList<MasterCostume3D> costume3Ds)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private int[] CreateReleasedActionSetIds(MasterSerialCodeCampaignRewardModel[] rewards)
    {
        // Generated implementations: 2, 60 bytes total.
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

    B2:
        if (x19 == 0) goto B18;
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        return Result();

    B18:
        TailCall(Unresolved);
    }

    private SerialCodeCampaignService.Response CreateResponse(int campaignId, UserSerialCodeProcessResponse response, long currentTime)
    {
        // Generated implementations: 3, 144 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B51;
        Service.SerialCodeCampaignService.GetReceivedRewards(/* … */);
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B56;
        if (x1 != 0) goto B60;
        goto B57;

    B7:
        goto B61;

    B56:
        UnresolvedCall();
        if (x1 != 0) goto B60;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B61:
        Service.SerialCodeCampaignService.CreateReleasedActionSetIds(/* … */);
        ReleasedActionSets.CreateReleasedActionSets(/* … */);
        if (w8 == 0) goto B64;
        if (x1 != 0) goto B68;
        goto B65;

    B64:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B65:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x23 != 0) goto B70;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B51;
        // cmp w8, #1
        if (x23 == 0) goto B34;
        if (x25 == 0) goto B41;
        if (ArmCondition.LT) goto B48;

    B31:
        if (x1 == 0) goto B51;
        // cmp w8, #3
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B31;
        goto B48;

    B34:
        if (x25 == 0) goto B47;
        if (ArmCondition.LT) goto B48;

    B37:
        if (x1 == 0) goto B51;
        // cmp w8, #3
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B37;
        goto B48;

    B41:
        if (ArmCondition.LT) goto B48;

    B43:
        if (x1 == 0) goto B51;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B51;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B43;
        goto B48;

    B47:
        if (ArmCondition.GE) goto B49;

    B48:
        Service.SerialCodeCampaignService.CreateCostume3DUserResources(/* … */);
        Service.SerialCodeCampaignService.CreateCostume3DUserResources(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B49:
        if (x8 == 0) goto B51;
        // cmp w8, #3

    B51:
        UnresolvedCall();
    }

    public UniTask<SerialCodeCampaignService.Response> ExecuteReceiveAPI(int campaignId, CancellationToken ct)
    {
        // Async MoveNext: 1348 bytes, 73 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserSerialCodeApi..ctor x1
        // Async call: Sekai.ApiData.UserSerialCodeProcessRequest..ctor x1
        // Async call: Sekai.Service.SerialCodeCampaignService.CreateResponse x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private MasterSerialCodeCampaignRewardModel[] GetReceivedRewards(int campaignId, IReadOnlyList<int> serialCodeCampaignRewardIds)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B103;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B103:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        MasterDataManager.GetSerialCodeCampaign(/* … */);
        UnresolvedCall();
        CallConstructor<MasterSerialCodeCampaignModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B78;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B72;
        goto B15;

    B12:
        if (w8 == 0) goto B48;

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        if (x21 == 0) goto B72;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B75;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x21 == 0) goto B73;
        if (x20 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        _ = MasterSerialCodeCampaignRewardModel.ExternalId;
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        AreaUtility.IsValidPeriod(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;

    B34:
        if (x19 == 0) goto B76;
        UnresolvedCall();
        goto B14;

    B36:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B39:
        _ = MasterSerialCodeCampaignRewardModel.ExternalId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B48:
        UnresolvedCall();
        goto B13;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.WriteLog(/* … */);
        goto B14;

    B58:
        if (x21 == 0) goto B66;

    B59:
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        if (x20 != 0) goto B79;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B69;
        if (w22 != 0) goto B71;

    B69:
        if (x19 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B71:
        return Result();

    B72:
        UnresolvedCall();
        goto B77;

    B73:
        UnresolvedCall();
        goto B77;

    B74:
        UnresolvedCall();
        goto B77;

    B75:
        UnresolvedCall();
        goto B77;

    B76:
        UnresolvedCall();

    B77:

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B59;
        goto B66;

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishAPI(APICore<UserSerialCodeProcessRequest, UserSerialCodeProcessResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        UserDataManager.UpdateAll(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return;

    B9:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        return;

    B12:
        UnresolvedCall();
    }

}
