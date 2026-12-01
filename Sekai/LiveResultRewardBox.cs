// Sekai.LiveResultRewardBox
namespace Sekai;

class LiveResultRewardBox
{
    public LiveResultRewardBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Play(bool skip)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsRewardBox.Play);

    B5:
        UnresolvedCall();
    }

    public void Setup(UserResource resource, string scoreRankStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B27;
        // cmp w11, w9
        if (ArmCondition.LO) goto B28;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B29;

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B29;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B10:
        UnresolvedCall();
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B14:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B30:
        if (x0 == 0) goto B36;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B36;
        UIPartsThumbnail.SetSizeDelta(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B36;
        TailCall(Sekai.UIPartsRewardBox.SetupSprite);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

}
