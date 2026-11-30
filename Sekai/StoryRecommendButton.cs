// Sekai.StoryRecommendButton
namespace Sekai;

class StoryRecommendButton
{
    public StoryRecommendButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetBgPartsColor(Color color)
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetRecommendText(UserStoryRecommendResponse.ReasonType reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #7
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B29;

    B7:
        return;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B29;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B29;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B29;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B29;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B29;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B29;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B31;
        TailJumpIndirect(x3);

    B31:
        UnresolvedCall();
    }

    public void Setup(StoryType storyType, int storyId, UserStoryRecommendResponse.ReasonType reason, UserStoryRecommendResponse.CategoryType category, Action<UIPartStoryBanner> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        StoryRecommendButton.SetRecommendText(/* … */);
        if (x0 == 0) goto B22;
        UIPartStoryBanner.Setup(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B13;
        if (w21 != 0) goto B20;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B10:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;
        goto B20;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B18:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B18;

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.UIPartStoryBanner.SetOnClickAction);

    B22:
        UnresolvedCall();
    }

}
