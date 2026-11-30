// Sekai.UserCardModel
namespace Sekai;

class UserCardModel
{
    public UserCardModel(UserCard userData)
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
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x10 == 0) goto B7;

    B7:
        // cmp x10, #0
        System.String.op_Equality(/* … */);
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B18;

    B17:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B18:
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LE) goto B25;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        return Result();

    B27:
        UnresolvedCall();
    }

    public UserCardModel(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetCard(/* … */);
        TailCall(Sekai.UserCardModel..ctor);

    B4:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public long get_CreatedAt()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_DefaultImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        // cmp x9, #0
        return Result();
    }

    public bool get_DoneSpecialTraining()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (x10 == 0) goto B4;

    B3:

    B4:
        // cmp x10, #0
        TailCall(System.String.op_Equality);

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x10 != 0) goto B3;
        goto B4;
    }

    public int get_DuplicateCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public UserCardEpisodeModel get_EpisodeFirst()
    {
        return Result();
    }

    public UserCardEpisodeModel get_EpisodeLast()
    {
        return Result();
    }

    public List<UserCardEpisode> get_Episodes()
    {
        return Result();
    }

    public bool get_Exists()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_Exp()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Level()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_MasterRank()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_SkillExp()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_SkillLevel()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_SpecialTrainingStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;

    B4:
        // cmp x9, #0
        return Result();
    }

    public int get_TotalExp()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_TotalSkillExp()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public CardTrainingType get_TrainingType()
    {
        return Result();
    }

    public long get_UserId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
