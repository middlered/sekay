// Sekai.Extensions.DoTweenExtention
namespace Sekai.Extensions;

class DoTweenExtention
{
    public static void SafeKill(Tweener tweener, bool callOnComplete)
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

}
