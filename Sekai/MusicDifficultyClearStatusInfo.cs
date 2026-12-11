// Sekai.MusicDifficultyClearStatusInfo
namespace Sekai;

class MusicDifficultyClearStatusInfo
{
    public MusicDifficultyClearStatusInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterMusicAllModel musicAll, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<string, MusicClearStatus> customScoreClearStatusDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B7;

    B4:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicUtility.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        return;

    B7:
        if (x21 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #0
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 == 0) goto B11;
        UIPartsMusicDifficultyClearStatus.Show(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel musicAll, MusicClearStatus clearStatus, bool hasCustomScore = false)
    {
        if (w3 == 0) goto B4;
        if (x0 == 0) goto B15;

    B32:
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 == 0) goto B15;

    B33:
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.Show);

    B4:
        if (x1 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterMusicAll.ExistDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        // cmp w1, #6
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B15;
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.Hide);

    B36:
        if (w0 == 0) goto B13;
        if (x0 != 0) goto B32;
        goto B15;

    B13:
        if (x0 == 0) goto B15;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 != 0) goto B33;

    B15:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel musicAll, UserMusicResult musicResult)
    {
        if (x2 == 0) goto B2;
        _ = UserMusicResult.ClearStatus;
        TailCall(Sekai.MusicDifficultyClearStatusInfo.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicSelectCellBase.ViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        UI.MusicSelectCellBase.ViewData.GetClearStatus(/* … */);
        TailCall(Sekai.MusicDifficultyClearStatusInfo.Setup);

    B3:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase viewData)
    {
        if (x1 == 0) goto B2;
        MusicViewDataBase.GetClearStatus(/* … */);
        TailCall(Sekai.MusicDifficultyClearStatusInfo.Setup);

    B2:
        UnresolvedCall();
    }

    public MusicDifficulty get_MusicDifficulty()
    {
        return Result();
    }

}
