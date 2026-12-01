// Sekai.Core.Live.MultiThumbnailViewGroup
namespace Sekai.Core.Live;

class MultiThumbnailViewGroup
{
    public MultiThumbnailViewGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayPraiseAction(int index)
    {
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.LE) goto B5;
        if (ArmCondition.LS) goto B7;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.Live.MultiThumbnailView.PlayPraiseAction);

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void SetYouIconColor(Color color)
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    public void Setup(MultiLivePartyMember[] members)
    {
        if (x8 == 0) goto B25;
        if (x1 == 0) goto B17;
        goto B4;

    B21:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;

    B4:
        // cmp x23, x9
        if (ArmCondition.GE) goto B18;
        // cmp x23, x9
        if (ArmCondition.GE) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B25;

    B8:
        // cmp x23, x9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B21;
        goto B25;

    B12:
        if (x8 == 0) goto B25;
        // cmp x23, x9
        if (ArmCondition.HS) goto B19;
        // cmp x23, x9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B25;
        Core.Live.MultiThumbnailView.Setup(/* … */);
        if (x8 != 0) goto B4;

    B25:
        UnresolvedCall();

    B17:
        // cmp w8, #0
        if (ArmCondition.GT) goto B25;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void StartFeverTime()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Core.Live.MultiThumbnailView.StartMultiLiveFeverTime(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void UpdateScore(ref LiveScore[] multiScores, MultiLiveType multiLiveType)
    {
        if (x8 == 0) goto B8;
        goto B4;

    B3:
        if (x8 == 0) goto B8;

    B4:
        // cmp x22, x9
        if (ArmCondition.GE) goto B9;
        if (x9 == 0) goto B8;
        // cmp x22, x10
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B8;
        Core.Live.MultiThumbnailView.UpdateScore(/* … */);
        goto B3;

    B9:
        return;

    B8:
        UnresolvedCall();
    }

    public Color get_ThumbnailGroupColor()
    {
        return Result();
    }

    public void set_ThumbnailGroupColor(Color value)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Core.Live.MultiThumbnailView.SetAlphaToAllView(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
