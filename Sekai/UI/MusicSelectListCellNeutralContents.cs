// Sekai.UI.MusicSelectListCellNeutralContents
namespace Sekai.UI;

class MusicSelectListCellNeutralContents
{
    public MusicSelectListCellNeutralContents()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual Vector2 GetCheckBoxOffSetMax()
    {
        return Result();
    }

    public void LoadJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B7;
        // cmp x10, x8
        if (ArmCondition.EQ) goto B14;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicUtility.GetJacketResourceInfo(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);

    B13:
        return;

    B14:
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);

    B15:
        UnresolvedCall();
    }

    private void LoadMusicJacket(MasterMusicAllModel musicAllModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetJacketResourceInfo(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);
    }

    private void LoadMusicJacket(MysekaiMusicRecordModel data)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);

    B2:
        UnresolvedCall();
    }

    private void LoadMusicJacket(string assetBundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x21 == 0) goto B10;

    B5:
        TailJumpIndirect(x7);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    private void Lock(bool isLock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = UIPartsThumbnail.LruCacheState;
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadJacket);
    }

    public void SetMysekaiSettingBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B9;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B11;

    B9:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)
    {
        UI.MusicSelectListCellContentsBase.Setup(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        UI.MusicSelectListCellNeutralContents.LoadJacket(/* … */);
        goto B11;

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        // cmp w8, #0
        UI.MusicSelectListCellNeutralContents.Lock(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.SetMysekaiSettingBGM);

    B12:
        UnresolvedCall();
    }

    public void UpdateViewData(MusicSelectCellBase.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if (w0 == 0) goto B8;
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);

    B8:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.GetJacketResourceInfo(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.LoadMusicJacket);

    B14:
        UnresolvedCall();
    }

    public bool get_ShowJacket()
    {
        return Result();
    }

    public void set_ShowJacket(bool value)
    {
        return;
    }

}
