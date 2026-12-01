// Sekai.MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCell
namespace Sekai.MusicScoreMaker.Outgame;

class SaveDraftMusicScoreSlotCell
{
    public SaveDraftMusicScoreSlotCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void Initialize(SaveDraftMusicScoreSlotCellData cellData, Action<int> onSelectedCallback)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void LoadJacketIfNeeded()
    {
        if (x8 == 0) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B7;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B7:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if (x8 == 0) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B7;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B7:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        return;

    B15:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B17:
        if (w8 == 0) goto B46;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        System.DateTime.ToString(/* … */);
        if (x20 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B48;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UI.UITextureLoader.LoadSync(/* … */);
        return;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B48:
        UnresolvedCall();
    }

    public void RefreshSelected()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
