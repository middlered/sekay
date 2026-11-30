// Sekai.MultiLivePartyMemberModel
namespace Sekai;

class MultiLivePartyMemberModel
{
    public MultiLivePartyMemberModel(MultiLivePartyMember data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void UpdateStatus(MultiLiveMultiplayConst.PartyMemberConnectStatus status)
    {
        return;
    }

    public int get_AccessoryLiveCostumeId()
    {
        return Result();
    }

    public int get_ActorNum()
    {
        return Result();
    }

    public int get_BodyLiveCostumeId()
    {
        return Result();
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_CardLv()
    {
        return Result();
    }

    public int get_CardMasterRank()
    {
        return Result();
    }

    public int get_CardSkillLv()
    {
        return Result();
    }

    public MultiLiveMultiplayConst.PartyMemberConnectStatus get_ConnectStatus()
    {
        return Result();
    }

    public UnitType get_CostumeUnitType()
    {
        return Result();
    }

    public CardImageType get_DefaultImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public string get_Difficulty()
    {
        return Result();
    }

    public FriendRequestStatus get_FriendRequestStatus()
    {
        return Result();
    }

    public int get_HairLiveCostumeId()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    public bool get_IsTraining()
    {
        return Result();
    }

    public bool get_IsTrainingImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        return Result();
    }

    public RoomUserHonorInfo get_MainHonor()
    {
        return Result();
    }

    public MemberCharacterRank[] get_MemberCharacterRank()
    {
        return Result();
    }

    public int[] get_SubCardIds()
    {
        return Result();
    }

    public string[] get_SubCardImages()
    {
        return Result();
    }

    public int[] get_SubCardSkillLv()
    {
        return Result();
    }

    public RoomUserHonorInfo[] get_SubHonors()
    {
        return Result();
    }

    public int get_TotalPowerIncludeBuff()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public string get_UserName()
    {
        return Result();
    }

    private string get_defaultImage()
    {
        return Result();
    }

    private void set_ConnectStatus(MultiLiveMultiplayConst.PartyMemberConnectStatus value)
    {
        return;
    }

}
