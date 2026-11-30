// Sekai.Mysekai.SlideNoticeRelationController<object>
namespace Sekai.Mysekai;

class SlideNoticeRelationController<object>
{
    public SlideNoticeRelationController()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask Enqueue(int index, Action<int> OnEnqueue)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsRelationControllerPlaying(int currentIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        goto B5;

    B4:
        if (x8 == 0) goto B19;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B17;
        // cmp x21, x23
        if (ArmCondition.EQ) goto B4;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B18;

    B14:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B15:
        goto B4;

    B16:

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public void SetRelationNoticeContoller(ISlideNoticeController[] relationContollers)
    {
        TailCall(Unresolved);
    }

}
