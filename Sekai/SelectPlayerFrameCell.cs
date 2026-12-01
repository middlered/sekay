// Sekai.SelectPlayerFrameCell
namespace Sekai;

class SelectPlayerFrameCell
{
    public SelectPlayerFrameCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        PlayerFrameCell.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B2:
        UnresolvedCall();
    }

    public void Setup(PlayerFrameModel model, bool isSelect, Action<int> onTap, Action<int> onLongPress)
    {
        // Generated implementations: 2, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.IsSetting;
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.ExistPlayerFrame;
        goto B30;

    B29:

    B30:
        if (x23 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.IsColorSettingCompleted;
        if (x23 != 0) goto B13;
        goto B23;

    B37:
        if (x23 == 0) goto B23;

    B13:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w8 == 0) goto B43;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayerFrameUtility.CreateDisplayModel(/* … */);
        if (x21 == 0) goto B23;
        PlayerFrameCell.Setup(/* … */);
        goto B19;

    B43:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B23;
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    public void SetupSelectFrame(bool isSelect)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
