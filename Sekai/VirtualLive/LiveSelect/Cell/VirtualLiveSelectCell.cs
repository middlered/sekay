// Sekai.VirtualLive.LiveSelect.Cell.VirtualLiveSelectCell
namespace Sekai.VirtualLive.LiveSelect.Cell;

class VirtualLiveSelectCell
{
    public VirtualLiveSelectCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    protected void OnLongPress()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public override void Setup(VirtualLiveSelectData.Setting setting, PhotonCCUStatus photonCcuStatus, Action<VirtualLiveSelectData.Setting> clickAction, Action<VirtualLiveSelectData.Setting> infoAction, Action<VirtualLiveSelectData.Setting> createRoomAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailCall(Sekai.VirtualLive.LiveSelect.Cell.VirtualLiveSelectCell.SetupGroupingVirtualLive);

    B4:
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        System.String.Concat(/* … */);
        goto B8;

    B7:

    B8:
        VirtualLive.LiveSelect.Cell.VirtualLiveSelectBaseCell.LoadAsset(/* … */);
        if (x21 == 0) goto B36;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (x21 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B12:
        UnresolvedCall();
        System.Enum.Equals(/* … */);

    B13:
        if (x21 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B36;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x21 == 0) goto B36;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        VirtualLiveUtility.GetUntilTimeText(/* … */);
        UI.CustomTextMesh.SetText(/* … */);
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B27;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B24:
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (x21 == 0) goto B36;
        UI.CustomTextMesh.SetText(/* … */);

    B27:
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);

    B31:
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        // cmp w8, #4
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    private void SetupGroupingVirtualLive()
    {
        VirtualLive.LiveSelect.Cell.VirtualLiveSelectBaseCell.LoadAsset(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B10:
        UnresolvedCall();
    }

}
