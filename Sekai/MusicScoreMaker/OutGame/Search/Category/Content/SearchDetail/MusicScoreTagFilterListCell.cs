// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterListCell
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicScoreTagFilterListCell
{
    public MusicScoreTagFilterListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x8 == 0) goto B6;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x8 == 0) goto B6;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        // cmp w24, w22
        // cmp w23, #1
        if (ArmCondition.LT) goto B11;

    B4:
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        if (x10 == 0) goto B19;
        // cmp w9, w11
        if (ArmCondition.HS) goto B20;
        if (x20 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterCell.Setup(/* … */);
        if (ArmCondition.NE) goto B4;

    B11:
        // cmp w24, w22
        if (ArmCondition.GE) goto B18;
        // cmp x8, x9

    B13:
        if (x8 == 0) goto B19;
        // cmp w23, w9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w23
        if (ArmCondition.NE) goto B13;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void Setup(MusicScoreTagFilterCellData[] tagCellDataArray, Action<int> onTagClicked)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
