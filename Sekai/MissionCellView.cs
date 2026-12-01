// Sekai.MissionCellView
namespace Sekai;

class MissionCellView
{
    public MissionCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetCompleteLabel(bool isComplete)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.Create(/* … */);
        goto B8;

    B7:

    B8:
        if (x19 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void SetMissionContent(string contentText)
    {
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void SetProgress(int current, int max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w20, w2
        // cmp w20, #0
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    public RectTransform get_RewardThumbnailRoot()
    {
        return Result();
    }

}
