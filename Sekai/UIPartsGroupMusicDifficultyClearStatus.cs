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

    B5:
        MusicUtility.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B9;

    B6:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase viewData)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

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
