// Sekai.MusicVideoLiveBootData
namespace Sekai;

class MusicVideoLiveBootData
{
    public MusicVideoLiveBootData(int musicId, int vocalId, MasterEpisodeMusicVideoCostume episodeMaster, MusicVideoFromEnter fromEnter)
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
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetEpisodeMusicVideoCostumeCharacter3DIdList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (x22 == 0) goto B10;
        if (ArmCondition.LT) goto B9;

    B20:
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
        // cmp x27, x8
        if (ArmCondition.LT) goto B20;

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
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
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

    B22:
        MasterDataManager.GetCharacter3D(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B22;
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
        if ((w8 & (1UL << 0)) != 0) goto B61;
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

    B61:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B106;
        if (x23 == 0) goto B72;
        if ((w24 & (1UL << 0)) == 0) goto B92;
        goto B66;

    B65:
        // cmp w19, #6
        if (ArmCondition.EQ) goto B55;

    B66:
        // cmp w19, #5
        if (ArmCondition.NE) goto B6;
        if (w28 == 0) goto B55;

    B6:
        if (x8 == 0) goto B106;
        // cmp w19, w9
        if (ArmCondition.HS) goto B56;
        if (x9 == 0) goto B106;
        // cmp w19, w9
        if (ArmCondition.HS) goto B56;
        if (x8 == 0) goto B106;
        if (w8 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();
        goto B65;

    B72:
        if ((w28 & (1UL << 0)) == 0) goto B107;
        if (x8 == 0) goto B106;
        if (w9 == 0) goto B56;
        if (x10 == 0) goto B106;
        if (w10 == 0) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #3
        if (ArmCondition.LO) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #3
        if (ArmCondition.EQ) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #5
        if (ArmCondition.LO) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #5
        if (ArmCondition.EQ) goto B56;
        if (x8 != 0) goto B54;
        goto B106;

    B92:
        goto B95;

    B125:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<LiveDeckData>(/* … */);
        UnresolvedCall();

    B94:
        // cmp w23, #0xa
        if (ArmCondition.EQ) goto B55;

    B95:
        // cmp w23, #9
        if (ArmCondition.NE) goto B97;
        if (w28 == 0) goto B55;

    B97:
        if (x8 == 0) goto B106;
        // cmp w10, w9
        if (ArmCondition.HS) goto B56;
        if (x9 == 0) goto B106;
        // cmp w10, w11
        if (ArmCondition.HS) goto B56;
        if (x21 == 0) goto B106;
        if (w8 == 0) goto B94;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterCard(/* … */);
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        if (x19 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x26 != 0) goto B125;

    B106:
        UnresolvedCall();

    B107:
        if (x8 == 0) goto B106;
        if (w9 == 0) goto B56;
        if (x10 == 0) goto B106;
        if (w10 == 0) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #3
        if (ArmCondition.LO) goto B56;
        // cmp w10, #3
        if (ArmCondition.LO) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B56;
        // cmp w10, #3
        if (ArmCondition.EQ) goto B56;
        if (x11 == 0) goto B106;
        if (w11 != 0) goto B106;
        // cmp w9, #5
        if (ArmCondition.LO) goto B56;
        // cmp w10, #5
        if (ArmCondition.LO) goto B56;
        if (x8 == 0) goto B106;

    B54:
        if (w8 != 0) goto B106;

    B55:
        return Result();

    B56:
        UnresolvedCall();
    }

    public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, MusicVideoFromEnter fromEnter, bool isOriginalMember = false, bool is6MemberMv = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<LiveBootDataBase>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        LiveDeckData.AttachFormationInfo(/* … */);
        if (w20 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        goto B17;

    B16:
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);

    B17:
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
