// Sekai.CutinData
namespace Sekai;

class CutinData
{
    private CutinData()
    {
        TailCall(System.Object..ctor);
    }

    private static CutinCardData CreateCardData(MultiLivePartyMember member, int cardId, string soundAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCard(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x0 == 0) goto B22;
        System.String.Contains(/* … */);
        if (x20 == 0) goto B22;
        // cmp w0, #0
        UnresolvedCall();
        if (x23 == 0) goto B22;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        UnresolvedCall();
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B18;
        if (x8 == 0) goto B22;
        // cmp w0, w9
        if (ArmCondition.HS) goto B23;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetMemberCardDefaultImageName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        // cmp w21, w9
        if (ArmCondition.HS) goto B23;
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetMemberCardDefaultImageName(/* … */);
        UnresolvedCall();

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static CutinData CreateComboCutinData(IngameComboCutin comboCutin)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B48;
        if (x21 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.CallGameCharacterUnitId;
        if (x22 == 0) goto B48;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B48;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.ResponseGameCharacterUnitId;
        if (x22 == 0) goto B48;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.Id;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B48;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x25 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        if (x25 == 0) goto B48;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        goto B24;

    B23:

    B24:
        if (x24 == 0) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetMemberCardDefaultImageName(/* … */);
        if (x24 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B48;
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x24 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        if (x24 == 0) goto B48;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x0 == 0) goto B48;
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        goto B41;

    B40:

    B41:
        if (x23 == 0) goto B48;
        UnresolvedCall();
        if (x21 == 0) goto B48;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        AssetBundleNames.GetMemberCardDefaultImageName(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        return Result();

    B48:
        UnresolvedCall();
    }

    public static CutinData CreateOutstandingCutinData(int index, MultiIngameCutin multiCutin, MultiLivePartyMember[] multiMembers)
    {
        // Generated implementations: 2, 128 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<MasterInGameCutInCharactersModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterInGameCutInCharactersModel.AssetBundleName1;
        CutinData.CreateCardData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterInGameCutInCharactersModel.AssetBundleName2;
        CutinData.CreateCardData(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = MasterInGameCutInCharactersModel.CallGameCharacterUnitId;
        if (x20 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = MasterInGameCutInCharactersModel.ResponseGameCharacterUnitId;
        if (x20 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B17;
        return Result();

    B17:
        UnresolvedCall();
    }

    public List<string> GetAssetBundleNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B10;
        AssetBundleNames.GetLiveCutinVoiceAssetBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public int get_CharacterId1()
    {
        return Result();
    }

    public int get_CharacterId2()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public CutinCardData get_MainCard()
    {
        return Result();
    }

    public MasterInGameCutInCharactersModel get_Master()
    {
        return Result();
    }

    public CutinCardData get_SubCard()
    {
        return Result();
    }

    public CutinData.CutinType get_Type()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    private void set_CharacterId1(int value)
    {
        return;
    }

    private void set_CharacterId2(int value)
    {
        return;
    }

    private void set_Id(int value)
    {
        return;
    }

    private void set_MainCard(CutinCardData value)
    {
        TailCall(Unresolved);
    }

    private void set_Master(MasterInGameCutInCharactersModel value)
    {
        TailCall(Unresolved);
    }

    private void set_SubCard(CutinCardData value)
    {
        TailCall(Unresolved);
    }

    private void set_Type(CutinData.CutinType value)
    {
        return;
    }

    private void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
