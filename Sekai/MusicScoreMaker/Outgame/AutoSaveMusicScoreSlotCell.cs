// Sekai.MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCell
namespace Sekai.MusicScoreMaker.Outgame;

class AutoSaveMusicScoreSlotCell
{
    public AutoSaveMusicScoreSlotCell()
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

    public void Initialize(AutoSaveMusicScoreSlotCellData cellData, Action<int> onSelectedCallback)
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
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B5:
        return;

    B6:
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
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B5:
        return;

    B6:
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
        if (x8 == 0) goto B20;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B32;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.DateTime.ToString(/* … */);
        if (x20 == 0) goto B32;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B32;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UI.UITextureLoader.LoadSync(/* … */);

    B19:
        return;

    B20:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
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
