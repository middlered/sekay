// Sekai.Mysekai.ContentList.ContentListSelectTab
namespace Sekai.Mysekai.ContentList;

class ContentListSelectTab
{
    public ContentListSelectTab()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GetBannerName(ContentListSelectTab.TabGroupType tabGroupType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w19, #1
        if (ArmCondition.GT) goto B20;
        if (w19 == 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.NE) goto B7;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(Sekai.WordingManager.Get);

    B20:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w19, #3
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.Get);
    }

    public void Setup(ContentListSelectTab.TabGroupType[] tabGroupTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B6:
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        if (x8 == 0) goto B14;
        // cmp x22, x9
        if (ArmCondition.HS) goto B15;
        Mysekai.ContentList.ContentListSelectTab.GetBannerName(/* … */);
        if (x24 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // cmp x22, x8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsTabGroup.Setup);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

}
