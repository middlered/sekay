// Sekai.MultiLiveLoadingPlayerCell
namespace Sekai;

class MultiLiveLoadingPlayerCell
{
    public MultiLiveLoadingPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Empty(int index)
    {
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ResetProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B5:
        UnresolvedCall();
    }

    public void SetNameText(string name)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    public void Setup(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        TailCall(Sekai.MultiLiveLoadingPlayerCell.UpdateProgress);

    B11:
        UnresolvedCall();
    }

    public void UpdateProgress(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        if (x0 == 0) goto B15;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B5;
        UnityEngine.UI.Image.set_fillAmount(/* … */);

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.GE) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        if (x19 == 0) goto B15;
        CallIndirect(x9);
        return;

    B15:
        UnresolvedCall();
    }

    public PlayerInfo get_PlayerInfo()
    {
        return Result();
    }

    public float get_Progress()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_PlayerInfo(PlayerInfo value)
    {
        TailCall(Unresolved);
    }

}
