// Sekai.MusicVideo.MusicVideoSelectListCell
namespace Sekai.MusicVideo;

class MusicVideoSelectListCell
{
    public MusicVideoSelectListCell()
    {
        TailCall(Sekai.MusicSelectListCell..ctor);
    }

    public override void ChangeHighlightDisplay(bool playAnimation = true)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        MusicSelectListCell.ChangeHighlightDisplay(/* … */);
        if (x0 == 0) goto B11;
        _ = MusicViewDataBase.IsCollaboration;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        UIPartsMusicCollaborationRibbon.SetText(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B30;

    B11:
        UnresolvedCall();
        goto B30;

    B12:
        UnresolvedCall();
        goto B30;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        goto B30;

    B16:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void ChangeNotHighlightedDisplay(bool playAnimation = true)
    {
        MusicSelectListCell.ChangeNotHighlightedDisplay(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase data, MusicDifficulty difficultyType)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicSelectListCell.Setup(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        UIPartsMusicCollaborationRibbon.set_Lock(/* … */);
        return;

    B5:
        UnresolvedCall();
        goto B19;

    B6:
        UnresolvedCall();
        goto B19;

    B7:
        UnresolvedCall();
        goto B19;

    B8:
        UnresolvedCall();
        goto B19;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogException);

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

}
