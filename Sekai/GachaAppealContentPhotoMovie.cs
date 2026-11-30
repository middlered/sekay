// Sekai.GachaAppealContentPhotoMovie
namespace Sekai;

class GachaAppealContentPhotoMovie
{
    public GachaAppealContentPhotoMovie()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void ForceFinish()
    {
        TailCall(Sekai.GachaAppealContentSeqItem.ForceFinish);
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        GachaAppealContentSeqItem.Initialize(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        GachaAppealContentSeqItem.Initialize(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B6:
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void OnMoveEndStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.FadeAlpha);
    }

    private void OnMovePlayStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.FadeAlpha);
    }

    public override void Play()
    {
        TailCall(Sekai.GachaAppealContentSeqItem.Play);
    }

    public override void PostProcess()
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsGachaMovieContent.Stop(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void Reset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        GachaAppealContentSeqItem.Reset(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        GachaAppealContentSeqItem.Reset(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public override void UnloadAll()
    {
        if (x21 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x20 == 0) goto B7;
        UIPartsGachaMovieContent.Stop(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
