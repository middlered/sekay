// Sekai.StampCardData
namespace Sekai;

class StampCardData
{
    public StampCardData()
    {
        TailCall(System.Object..ctor);
    }

    private void CreateMasterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x24 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B21:
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        if (x22 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (x21 == 0) goto B20;
        StampMissionData.CreateDataMultipleProgress(/* … */);
        goto B13;

    B11:
        if (x21 == 0) goto B20;
        StampMissionData.CreateData(/* … */);

    B13:
        if (x0 == 0) goto B20;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B21;

    B24:
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x21 == 0) goto B20;
        StampMissionData.CreateCompleteMissionData(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void CreateMissionData()
    {
        // Generated implementations: 3, 140 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B102;
        if (x20 == 0) goto B102;
        // cmp w8, #1
        if (ArmCondition.LT) goto B130;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B102;
        if (x0 == 0) goto B102;
        MasterDataManager.GetMasterPanelMissionSheetInSession(/* … */);
        if (x0 == 0) goto B102;
        if (w8 == 0) goto B12;
        if (x23 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B109;
        if (x22 != 0) goto B23;
        goto B110;

    B109:
        UnresolvedCall();
        if (x22 != 0) goto B23;

    B110:
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B102;
        if (x9 == 0) goto B113;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B113:
        UnresolvedCall();
        goto B114;

    B29:

    B114:
        CallIndirect(x9);

    B31:

    B32:
        if (x23 == 0) goto B73;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x23 == 0) goto B74;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        // cmp w8, w9
        if (ArmCondition.NE) goto B32;
        _ = MasterPanelMission.IsAmPmMission;
        if ((w0 & (1UL << 0)) == 0) goto B125;
        StampCardData.CreateMultiProgressMissionData(/* … */);
        goto B31;

    B125:
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        if (x24 == 0) goto B76;
        StampMissionData.CreateData(/* … */);
        goto B31;

    B53:
        if (x24 == 0) goto B61;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);

    B61:
        if (x23 != 0) goto B103;
        // cmp w27, #9
        if (ArmCondition.EQ) goto B64;
        if (w27 != 0) goto B101;

    B64:
        if (x22 != 0) goto B70;
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        _ = MasterPanelMission.IsAmPmMission;
        if (w0 == 0) goto B68;
        if (x22 == 0) goto B102;
        StampMissionData.CreateDataMultipleProgress(/* … */);
        goto B70;

    B68:
        if (x22 == 0) goto B102;
        StampMissionData.CreateData(/* … */);

    B70:
        if (x0 == 0) goto B102;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B6;
        goto B130;

    B73:
        UnresolvedCall();
        goto B123;

    B74:
        UnresolvedCall();
        goto B123;

    B75:
        UnresolvedCall();
        goto B123;

    B76:
        UnresolvedCall();
        goto B123;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B54;
        goto B61;

    B130:
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        if (x1 != 0) goto B122;
        if (w9 != 0) goto B121;
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B122:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B102;
        if (x9 == 0) goto B102;
        if (x21 == 0) goto B102;
        StampMissionData.CreateCompleteMissionData(/* … */);
        if (x0 == 0) goto B102;
        UnresolvedCall();

    B101:
        return;

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B123:

    B124:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private StampMissionData CreateMultiProgressMissionData(MasterPanelMission missionMaster, UserPanelMission userMission)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<StampCardData.<>c__DisplayClass34_0>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StampMissionData>(/* … */);
        if (x8 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.NE) goto B31;
        if (x21 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x11 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.LT) goto B22;

    B10:
        if (x12 == 0) goto B30;
        // cmp x13, #1
        // cmp x13, #2
        if (ArmCondition.NE) goto B10;
        if (x10 == 0) goto B14;

    B14:
        if (x1 == 0) goto B30;
        // cmp w10, w9
        if (x8 == 0) goto B24;
        goto B24;

    B31:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Debug.LogError(/* … */);
        if (x21 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B22:
        if (x1 == 0) goto B30;

    B24:
        if (x19 == 0) goto B30;
        // cmp w8, w9
        StampMissionData.CreateDataMultipleProgress(/* … */);
        goto B29;

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);

    B27:
        if (x19 == 0) goto B30;
        StampMissionData.CreateData(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
    }

    public void Setup(int campaignId, int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void Setup(int campaignId, int cardId, MasterPanelMissionSheet sheet)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        TailCall(Sekai.StampCardData.CreateMasterData);

    B2:
        return;
    }

    public void Setup(int campaignId, int cardId, UserPanelMissionSheet selectedSheet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterPanelMissionSheetInSession(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B10;
        TailCall(Sekai.StampCardData.CreateMissionData);

    B8:
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public int get_CampaignId()
    {
        return Result();
    }

    public string get_CardAssetBundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_GroupId()
    {
        return Result();
    }

    public bool get_IsDummy()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    public List<StampMissionData> get_MissionDataList()
    {
        return Result();
    }

    public int get_SheetId()
    {
        return Result();
    }

    public MasterPanelMissionSheet get_SheetMaster()
    {
        return Result();
    }

    private void set_CampaignId(int value)
    {
        return;
    }

    private void set_CardId(int value)
    {
        return;
    }

    private void set_GroupId(int value)
    {
        return;
    }

    private void set_MissionDataList(List<StampMissionData> value)
    {
        TailCall(Unresolved);
    }

    private void set_SheetId(int value)
    {
        return;
    }

    private void set_SheetMaster(MasterPanelMissionSheet value)
    {
        TailCall(Unresolved);
    }

}
