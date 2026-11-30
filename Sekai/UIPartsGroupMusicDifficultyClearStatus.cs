// Sekai.UIPartsGroupMusicDifficultyClearStatus
namespace Sekai;

class UIPartsGroupMusicDifficultyClearStatus
{
    public UIPartsGroupMusicDifficultyClearStatus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel masterMusicAllModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B11:
        MusicUtility.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B9;

    B6:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase viewData)
    {
        if (x22 == 0) goto B6;
        // cmp w8, #1
        if (x1 == 0) goto B14;
        if (ArmCondition.LT) goto B15;

    B11:
        if (x20 == 0) goto B6;
        MusicViewDataBase.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B11;
        goto B15;

    B14:
        if (ArmCondition.GE) goto B16;

    B15:
        return;

    B16:

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
