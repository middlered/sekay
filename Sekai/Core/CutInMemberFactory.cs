// Sekai.Core.CutInMemberFactory
namespace Sekai.Core;

class CutInMemberFactory
{
    protected CutInMemberFactory()
    {
        TailCall(System.Object..ctor);
    }

    private static void CreateAnotherCutInMember(MusicVideoData[] cutInMusicVideoDataArray, LiveCharacterModelData[] cutInMembers, int cutInCount)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.LT) goto B61;
        if (x19 == 0) goto B63;
        if (x20 == 0) goto B57;
        goto B8;

    B6:
        CP.LogUtility.LogError(/* … */);

    B7:
        // cmp x28, x26
        if (ArmCondition.EQ) goto B61;

    B8:
        // cmp x26, x8
        if (ArmCondition.HS) goto B62;
        if (x8 != 0) goto B7;
        // cmp x26, x8
        if (ArmCondition.HS) goto B62;
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B22:
        if (x22 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B42;
        // cmp x26, x8
        if (ArmCondition.HS) goto B62;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (w9 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B37:
        // cmp x26, x8
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        goto B7;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B42:
        UnresolvedCall();
        if (x0 == 0) goto B63;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B45:
        if (w8 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B48:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B51:
        // cmp w8, #2
        if (ArmCondition.LS) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B64;

    B54:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;
        goto B14;

    B57:

    B58:
        if (w8 == 0) goto B62;
        if (x10 == 0) goto B63;
        if (w22 != 0) goto B58;

    B61:
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static LiveCharacterModelData[] CreateAnotherCutInMembers(LiveBootDataBase liveBootData, MusicVideoData[] cutInMusicVideoDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B38;
        if (w21 == 0) goto B23;
        if (x20 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x23 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (w8 != 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B37;

    B13:
        if (x8 == 0) goto B38;
        Core.CutInMemberFactory.CreateAnotherCutInMembersDeck(/* … */);
        return Result();

    B15:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B17:
        if (w8 == 0) goto B35;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B25:
        if (w8 == 0) goto B31;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B37:
        Core.CutInMemberFactory.GetPartyMembers(/* … */);
        Core.CutInMemberFactory.CreateAnotherCutInMembersMulti(/* … */);
        return Result();

    B38:
        UnresolvedCall();
    }

    private static void CreateAnotherCutInMembersDeck(int musicId, LiveDeckMember[] deckMembers, MusicVideoData[] cutInMusicVideoDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers, int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B16;
        UnresolvedCall();
        // cmp w26, #1
        if (ArmCondition.LT) goto B14;
        if (x0 == 0) goto B17;

    B6:
        // cmp x22, x8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        CallConstructor<AnotherCutInCharacterData>(/* … */);
        if (x27 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        // cmp x22, x8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        // cmp x20, x22
        if (ArmCondition.NE) goto B6;

    B12:
        // cmp x24, x8
        if (ArmCondition.HS) goto B18;
        Core.CutInMemberFactory.OverrideCharacterOneDeck(/* … */);
        // cmp x20, x24
        if (ArmCondition.NE) goto B12;

    B14:
        TailCall(Sekai.Core.CutInMemberFactory.CreateAnotherCutInMember);

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<AnotherCutInCharacterData>(/* … */);
        UnresolvedCall();
    }

    private static void CreateAnotherCutInMembersMulti(int musicId, MultiLivePartyMember[] partyMembers, MultiLiveFormationData[] formations, MusicVideoData[] cutInMusicVideoDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers, int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B11;
        if (x25 == 0) goto B22;

    B6:
        // cmp x23, x8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        CallConstructor<AnotherCutInCharacterData>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B9:
        // cmp x23, x8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        // cmp x24, x23
        if (ArmCondition.NE) goto B6;

    B11:
        if (x20 == 0) goto B19;
        Core.CutInMemberFactory.CreatePartyToFormationIndex(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        if (x28 == 0) goto B21;
        if (x22 == 0) goto B21;

    B16:
        // cmp x20, x8
        if (ArmCondition.GE) goto B23;
        // cmp w5, w8
        if (ArmCondition.HS) goto B23;
        Core.CutInMemberFactory.OverrideCharacterOneMulti(/* … */);
        // cmp x21, x20
        if (ArmCondition.NE) goto B16;

    B19:
        TailCall(Sekai.Core.CutInMemberFactory.CreateAnotherCutInMember);

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<AnotherCutInCharacterData>(/* … */);
        UnresolvedCall();
    }

    public static LiveCharacterModelData[] CreateNormalCutInMembers(LiveBootDataBase liveBootData, CharacterInfo[] characterInfos, MusicVideoData[] cutInMusicVideoDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B44;
        if (w19 == 0) goto B26;
        if (x20 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x24 == 0) goto B18;
        UnresolvedCall();
        Core.CutInMemberFactory.CreateNormalCutInMembersDeckIndex(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B32;
        if (x0 == 0) goto B44;
        if (x20 == 0) goto B42;

    B11:
        // cmp w25, w8
        if (ArmCondition.HS) goto B45;
        // cmp w8, w9
        if (ArmCondition.HS) goto B45;
        if (x23 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B15:
        // cmp w25, w8
        if (ArmCondition.HS) goto B45;
        UnresolvedCall();
        // cmp w19, w25
        if (ArmCondition.NE) goto B11;
        goto B32;

    B18:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B20:
        if (w8 == 0) goto B39;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);

    B26:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B28:
        if (w8 == 0) goto B35;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        return Result();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        if (w8 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.HS) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    private static int[] CreateNormalCutInMembersDeckIndex(CharacterInfo[] characterInfos, MusicVideoData[] cutInMusicVideoDataArray, int cutInCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B35;
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (x0 == 0) goto B20;
        if (ArmCondition.LT) goto B19;
        goto B8;

    B7:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B19;

    B8:
        if (x11 == 0) goto B35;
        if (x13 == 0) goto B35;
        if (w11 == 0) goto B34;
        // cmp w12, #1
        if (ArmCondition.LT) goto B7;

    B13:
        // cmp w15, w13
        if (ArmCondition.EQ) goto B16;
        // cmp w12, w11
        if (ArmCondition.NE) goto B13;
        goto B7;

    B16:
        // cmp x10, x12
        if (ArmCondition.HS) goto B34;
        goto B7;

    B18:
        // cmp w8, #1
        if (ArmCondition.GE) goto B31;

    B19:
        return Result();

    B20:
        if (ArmCondition.LT) goto B19;
        goto B23;

    B22:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B19;

    B23:
        if (x11 == 0) goto B35;
        if (x12 == 0) goto B35;
        if (w11 == 0) goto B34;
        // cmp w11, #1
        if (ArmCondition.LT) goto B22;

    B28:
        // cmp w14, w12
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B28;
        goto B22;

    B31:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private static void CreatePartyToFormationIndex(MultiLiveFormationData[] formations, MultiLivePartyMember[] partyMembers, int[] formationPartyIndexArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B6:
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;

    B8:
        // cmp w27, w8
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.String.Equals(/* … */);
        if (w0 != 0) goto B16;
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B13:
        if (x19 == 0) goto B28;
        // cmp w27, w8
        if (ArmCondition.LO) goto B19;
        goto B29;

    B16:
        if (x19 == 0) goto B28;
        // cmp w27, w8
        if (ArmCondition.HS) goto B29;
        // cmp w27, w8
        if (ArmCondition.HS) goto B29;

    B19:
        // cmp w8, w9
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B6;
        goto B27;

    B26:
        // cmp w8, #0
        if (ArmCondition.GT) goto B28;

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private static MultiLivePartyMember[] GetPartyMembers(MultiLiveBootData liveBootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B22;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B24;

    B7:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        return Result();

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x8 != 0) goto B7;

    B24:
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 == 0) goto B34;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B36:
        UnresolvedCall();
    }

    private static bool IsMatchingCharacter(LiveCharacterModelData member, AnotherCutInCharacterData characterData)
    {
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B7;
        // cmp w8, w9
        return Result();

    B4:
        if (x8 == 0) goto B7;
        if (x1 == 0) goto B7;
        // cmp w8, w9
        return Result();

    B7:
        UnresolvedCall();
    }

    private static void LogPartyMembers(MultiLivePartyMember[] partyMembers, MultiLiveFormationData[] formations, int[] partyToFormationIndex)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x20 == 0) goto B20;
        System.Text.StringBuilder.AppendLine(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        System.String.Concat(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        System.String.Concat(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private static void OverrideCharacterMulti(int musicId, MusicVideoData[] cutInMusicVideoDataArray, int partyCount, int[] partyToFormationIndex, AnotherCutInCharacterData[] characterDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers)
    {
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        if (x3 == 0) goto B9;
        if (x6 == 0) goto B9;

    B4:
        // cmp x25, x8
        if (ArmCondition.GE) goto B8;
        // cmp w5, w8
        if (ArmCondition.HS) goto B8;
        Core.CutInMemberFactory.OverrideCharacterOneMulti(/* … */);
        // cmp x26, x25
        if (ArmCondition.NE) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private static void OverrideCharacterOneDeck(int musicId, MusicVideoData[] cutInMusicVideoDataArray, AnotherCutInCharacterData characterData, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers, int formationIndex)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.CutInMemberFactory.<>c__DisplayClass9_0>(/* … */);
        if (x25 == 0) goto B35;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        DeckUtility.IsMatchCutInCostumeSelect(/* … */);
        if (w0 != 0) goto B7;
        goto B28;

    B6:
        UnresolvedCall();
        DeckUtility.IsMatchCutInCostumeSelect(/* … */);
        if (w0 == 0) goto B28;

    B7:
        if (x8 == 0) goto B35;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B28;
        if (x19 == 0) goto B35;
        // cmp w0, w8
        if (ArmCondition.GE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B32;
        // cmp w22, w8
        if (ArmCondition.HS) goto B36;
        if (x8 != 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmp w22, w8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        goto B28;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B21;
        goto B20;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void OverrideCharacterOneMulti(int musicId, MusicVideoData[] cutInMusicVideoDataArray, AnotherCutInCharacterData[] characterDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData member, int formationIndex)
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
        if (x22 == 0) goto B37;
        // cmp w8, w21
        if (ArmCondition.LS) goto B38;
        if (w8 == 0) goto B7;
        DeckUtility.IsMatchCutInCostumeSelect(/* … */);
        if (w0 != 0) goto B8;
        goto B29;

    B7:
        UnresolvedCall();
        DeckUtility.IsMatchCutInCostumeSelect(/* … */);
        if (w0 == 0) goto B29;

    B8:
        // cmp w8, w21
        if (ArmCondition.LS) goto B38;
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DeckUtility.GetCutInSlotIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B29;
        if (x19 == 0) goto B37;
        // cmp w0, w8
        if (ArmCondition.GE) goto B20;
        if (x20 == 0) goto B33;
        if (x8 != 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        // cmp w23, w8
        if (ArmCondition.HS) goto B38;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B33:
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.LS) goto B38;
        if (x8 == 0) goto B37;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B22;
        goto B21;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void OverrideCharacterSingle(int musicId, MusicVideoData[] cutInMusicVideoDataArray, int characterCount, AnotherCutInCharacterData[] characterDataArray, LiveCharacterModelData[] cutInMembers, LiveCharacterModelData[] mainMembers)
    {
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        if (x3 == 0) goto B7;

    B3:
        // cmp x24, x8
        if (ArmCondition.HS) goto B6;
        Core.CutInMemberFactory.OverrideCharacterOneDeck(/* … */);
        // cmp x25, x24
        if (ArmCondition.NE) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

}
