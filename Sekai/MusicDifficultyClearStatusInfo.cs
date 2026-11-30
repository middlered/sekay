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
        // cmp w22, #6
        if (ArmCondition.NE) goto B13;
        if (x21 == 0) goto B9;
        _ = MasterMusicAllModel.ExistsAppend;
        if (w0 == 0) goto B18;
        goto B14;

    B13:
        if (x21 == 0) goto B9;

    B14:
        if (x23 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterMusicAll.ExistDifficulty(/* … */);
        UIPartsMusicDifficultyClearStatus.SetClearStatusImage(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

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
