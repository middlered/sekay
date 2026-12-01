// Sekai.LiveMusicData
namespace Sekai;

class LiveMusicData
{
    public LiveMusicData(int musicId, string difficulty, int vocalId, string liveType, LiveMusicData.CollaborationModeState collaboModeState)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B11;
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
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        MusicUtility.GetPlayLevelScore(/* … */);
        UnresolvedCall();
        LiveMusicData.GetMasterCollaborationMode(/* … */);
        UnresolvedCall();

    B44:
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
        goto B44;

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private MasterCollaborationModeModel GetMasterCollaborationMode(MasterMusicAll musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterLimitedTimeMusic(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCollaborationMode(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<MasterCollaborationModeModel>(/* … */);

    B18:
        return Result();

    B11:
        return Result();

    B13:
        UnresolvedCall();
    }

    public LiveMusicData.CollaborationModeState get_CollaboModeState()
    {
        return Result();
    }

    public MasterMusicCollaboration get_Collaboration()
    {
        return Result();
    }

    public MasterCollaborationModeModel get_CollaborationMode()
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

    private void set_CollaboModeState(LiveMusicData.CollaborationModeState value)
    {
        return;
    }

    public void set_Collaboration(MasterMusicCollaboration value)
    {
        TailCall(Unresolved);
    }

    private void set_CollaborationMode(MasterCollaborationModeModel value)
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
