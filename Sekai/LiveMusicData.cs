// Sekai.LiveMusicData
namespace Sekai;

class LiveMusicData
{
    public LiveMusicData(int musicId, string difficulty, int vocalId, string liveType)
    {
        // Generated implementations: 2, 80 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetPlayLevelScore(/* … */);
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        goto B39;

    B13:
        UnresolvedCall();
        goto B39;

    B14:
        UnresolvedCall();
        goto B39;

    B15:
        UnresolvedCall();
        goto B39;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        goto B10;

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MasterMusicCollaboration get_Collaboration()
    {
        return Result();
    }

    public MasterMusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public bool get_IsCollaboration()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterMusic get_Music()
    {
        return Result();
    }

    public MasterPlayLevelScore get_Score()
    {
        return Result();
    }

    public MasterMusicVocal get_Vocal()
    {
        return Result();
    }

    public void set_Collaboration(MasterMusicCollaboration value)
    {
        TailCall(Unresolved);
    }

    public void set_Difficulty(MasterMusicDifficulty value)
    {
        TailCall(Unresolved);
    }

    public void set_Music(MasterMusic value)
    {
        TailCall(Unresolved);
    }

    public void set_Score(MasterPlayLevelScore value)
    {
        TailCall(Unresolved);
    }

    public void set_Vocal(MasterMusicVocal value)
    {
        TailCall(Unresolved);
    }

}
