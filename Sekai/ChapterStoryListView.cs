// Sekai.ChapterStoryListView
namespace Sekai;

class ChapterStoryListView
{
    public ChapterStoryListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateStoryList()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B82:
        if (x8 == 0) goto B112;
        if (x0 == 0) goto B112;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if (x20 == 0) goto B54;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        // cmp w10, w9
        if (ArmCondition.LO) goto B52;
        // cmp x8, x1
        if (ArmCondition.NE) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B84:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B85:
        if (x9 == 0) goto B86;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B86:
        UnresolvedCall();
        goto B87;

    B32:

    B87:
        CallIndirect(x9);

    B34:
        if (x20 != 0) goto B113;
        if (x8 == 0) goto B112;
        if (x0 == 0) goto B112;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x21 == 0) goto B112;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        Story.UI.StorySelectCellGroupView.ViewData.SetCellMarginType(/* … */);
        if (x8 == 0) goto B112;
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B112;
        Story.UI.StorySelectCellGroupView.Setup(/* … */);
        Story.UI.StorySelectCellGroupView.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B112;

    B99:
        if (x0 == 0) goto B112;
        // cmp w21, w8
        if (ArmCondition.GE) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x22 == 0) goto B112;
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B106;
        goto B107;

    B106:
        // cmp w8, #0

    B107:
        Story.UI.StorySelectCellGroupView.ViewData.SetCellMarginType(/* … */);
        if (x8 == 0) goto B112;
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B112;
        Story.UI.StorySelectCellGroupView.Setup(/* … */);
        Story.UI.StorySelectCellGroupView.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B99;

    B112:
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B112;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        return;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B113:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B85;
        goto B34;

    B115:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private StorySelectCellGroupView.ViewData.MarginType GetCellMarginType(StorySelectCellGroupView.ViewData viewData, int cellIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        // cmp w19, #0
        return Result();

    B7:
        // cmp w19, #0
        // tst w9, w8
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(int eventId, bool isMemorialStory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        StoryViewUtility.GetGroupViewDataList(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ChapterStoryListView.CreateStoryList);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public Action<StorySelectCell.ViewData> get_OnClickCell()
    {
        return Result();
    }

    public void set_OnClickCell(Action<StorySelectCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
