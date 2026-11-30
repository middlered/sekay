// Sekai.MusicDifficultyClearStatusInfo
namespace Sekai;

class MusicDifficultyClearStatusInfo
{
    public MusicDifficultyClearStatusInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterMusicAllModel musicAll, MusicClearStatus clearStatus)
    {
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        if (x21 == 0) goto B9;
        _ = MasterMusicAllModel.ExistsAppend;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.Hide);

    B5:
        if (x21 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsMusicDifficultyClearStatus.Show);

    B9:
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
