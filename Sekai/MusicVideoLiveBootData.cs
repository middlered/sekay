// Sekai.MusicVideoLiveBootData
namespace Sekai;

class MusicVideoLiveBootData
{
    public MusicVideoLiveBootData(int musicId, int vocalId, MasterEpisodeMusicVideoCostume episodeMaster, MusicVideoFromEnter fromEnter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetEpisodeMusicVideoCostumeCharacter3DIdList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (x22 == 0) goto B10;
        if (ArmCondition.LT) goto B9;

    B8:
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B8;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        TailCall(Unresolved);

    B10:
        if (ArmCondition.LT) goto B12;
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);

    B12:
        UnresolvedCall();
    }

    public MusicVideoLiveBootData(int musicId, int vocalId, int[] characterIds, MusicVideoFromEnter fromEnter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (x21 == 0) goto B13;
        if (ArmCondition.LT) goto B12;

    B8:
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B8;
        goto B11;

    B10:
        // cmp w8, #0
        if (ArmCondition.GT) goto B15;

    B11:
        if (x21 == 0) goto B15;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        TailCall(Unresolved);

    B13:
        if (ArmCondition.LT) goto B15;
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);

    B15:
        UnresolvedCall();
    }

    public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, bool isOriginalMember = false, bool is6MemberMv = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B56;
        if (x22 == 0) goto B23;

    B6:
        if (x8 == 0) goto B56;
        // cmp w25, w9
        if (ArmCondition.HS) goto B57;
        if (x9 == 0) goto B56;
        // cmp w25, w10
        if (ArmCondition.HS) goto B57;
        if (x22 == 0) goto B56;
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if ((w28 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        goto B19;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCard(/* … */);
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        if (x19 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x19 == 0) goto B56;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);

    B19:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();

    B20:
        // cmp w25, #4
        if (ArmCondition.HI) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        goto B55;

    B23:
        if (x8 == 0) goto B56;
        if (w9 == 0) goto B57;
        if (x10 == 0) goto B56;
        if (w10 == 0) goto B57;
        if (x10 == 0) goto B56;
        if (w10 != 0) goto B56;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        if (w10 != 0) goto B56;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        // cmp w10, #3
        if (ArmCondition.LO) goto B57;
        if (x10 == 0) goto B56;
        if (w10 != 0) goto B56;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        // tst w10, #0xfffffffc
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        if (w10 != 0) goto B56;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B57;
        if (x10 == 0) goto B56;
        // cmp w10, #5
        if (ArmCondition.LO) goto B57;
        if (x10 == 0) goto B56;
        if (w10 != 0) goto B56;
        if (w27 == 0) goto B55;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B57;
        if (x9 == 0) goto B56;
        // cmp w9, #6
        if (ArmCondition.LO) goto B57;
        if (x8 == 0) goto B56;
        if (w8 != 0) goto B56;

    B55:
        return Result();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

    public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, MusicVideoFromEnter fromEnter, bool isOriginalMember = false, bool is6MemberMv = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        LiveDeckData.AttachFormationInfo(/* … */);
        if (w20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);

    B11:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public MusicVideoFromEnter get_FromEnter()
    {
        return Result();
    }

    public void set_FromEnter(MusicVideoFromEnter value)
    {
        return;
    }

}
