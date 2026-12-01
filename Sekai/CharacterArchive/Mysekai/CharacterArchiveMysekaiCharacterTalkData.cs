// Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData
namespace Sekai.CharacterArchive.Mysekai;

class CharacterArchiveMysekaiCharacterTalkData
{
    public CharacterArchiveMysekaiCharacterTalkData()
    {
        TailCall(System.Object..ctor);
    }

    public CharacterArchiveMysekaiCharacterTalkData(MasterCharacterArchiveMysekaiCharacterTalkGroup characterTalkGroup, MasterMysekaiCharacterTalk[] characterTalks, IReadOnlyDictionary<int, UserMysekaiCharacterTalk> groupingUserCharacterTalks)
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterCharacterArchiveMysekaiCharacterTalkGroupModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;
        _ = MasterCharacterArchiveMysekaiCharacterTalkGroupModel.CharacterArchiveMysekaiCharacterTalkGroupTagId;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        _ = MasterCharacterArchiveMysekaiCharacterTalkGroupModel.CharacterArchiveMysekaiCharacterTalkGroupTagId;
        if (x23 == 0) goto B38;
        MasterDataManager.GetMasterCharacterArchiveMysekaiCharacterTalkGroupTag(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData.SetupUserData(/* … */);
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData.GetCharacterTalkType(/* … */);
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (w9 == 0) goto B39;
        if (x0 == 0) goto B14;
        ApiData.MasterMysekaiCharacterTalk.GetMasterMysekaiCharacterTalkTweet(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<MasterMysekaiCharacterTalkTweetModel>(/* … */);
        TailCall(Unresolved);

    B14:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B27:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B29:
        if (w8 == 0) goto B35;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B31:
        if (w8 == 0) goto B37;

    B32:
        goto B22;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B37:
        UnresolvedCall();
        goto B32;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private CharacterArchiveMysekaiCharacterTalkData.MysekaiCharacterTalkType GetCharacterTalkType()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (w9 == 0) goto B17;
        if (x0 == 0) goto B21;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B21;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        if (w9 == 0) goto B22;

    B20:
        if (x19 != 0) goto B26;
        goto B23;

    B21:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B22:
        UnresolvedCall();
        if (x19 != 0) goto B26;

    B23:
        if (w10 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private UserMysekaiCharacterTalk[] GetUserMysekaiCharacterTalks(IReadOnlyDictionary<int, UserMysekaiCharacterTalk> groupingUserCharacterTalks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B32;
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (x20 == 0) goto B19;
        if (ArmCondition.LT) goto B31;
        goto B35;

    B34:
        // cmp w24, w8
        if (ArmCondition.GE) goto B30;

    B35:
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B34;
        goto B16;

    B15:
        CallIndirect(x8);
        if (w0 == 0) goto B34;

    B16:
        UnresolvedCall();
        goto B34;

    B17:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B32;

    B19:
        if (ArmCondition.LT) goto B32;

    B36:
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        // cmp w24, w8
        if (ArmCondition.LT) goto B36;

    B30:
        if (x20 == 0) goto B32;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B32:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterCharacterArchiveMysekaiCharacterTalkGroupModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterMysekaiCharacterTalkTweetModel>(/* … */);
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public void SetupUserData(IReadOnlyDictionary<int, UserMysekaiCharacterTalk> groupingUserCharacterTalks)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData.GetUserMysekaiCharacterTalks(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B20;
        if (x1 != 0) goto B22;
        goto B11;

    B8:
        return;

    B9:
        return;

    B20:
        UnresolvedCall();
        if (x1 != 0) goto B22;

    B11:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public MasterCharacterArchiveMysekaiCharacterTalkGroupModel get_CharacterTalkGroup()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalkTweetModel get_CharacterTalkTweet()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalk get_MainCharacterTalk()
    {
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (w9 == 0) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool get_ShouldShow()
    {
        return Result();
    }

    public UserMysekaiCharacterTalk[] get_UserMysekaiCharacterTalks()
    {
        return Result();
    }

    private void set_CharacterTalkGroup(MasterCharacterArchiveMysekaiCharacterTalkGroupModel value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterTalkTweet(MasterMysekaiCharacterTalkTweetModel value)
    {
        TailCall(Unresolved);
    }

    private void set_ShouldShow(bool value)
    {
        return;
    }

    private void set_UserMysekaiCharacterTalks(UserMysekaiCharacterTalk[] value)
    {
        TailCall(Unresolved);
    }

}
