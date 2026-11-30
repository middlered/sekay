// Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel
namespace Sekai.StoryFavorite;

class StoryFavoriteCommentListDialogCellViewModel
{
    public StoryFavoriteCommentListDialogCellViewModel()
    {
        TailCall(System.Object..ctor);
    }

    public bool CanReportUserCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.CommunityReportUtility.CanReportUserId);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.CommunityReportUtility.CanReportUserId);
    }

    public string GetCommentByHorizontalWrapMode(HorizontalWrapMode horizontalWrapMode)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B3;
        if (w1 != 0) goto B4;
        return Result();

    B3:
        TailCall(CP.Extensions.StringExtensions.RemoveNewlineCharacter);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetCommunityReportButtonText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CommunityReportUtility.CanReportUserId(/* … */);
        // cmp w0, #0
        return Result();
    }

    public bool IsBlocked()
    {
        // Generated implementations: 2, 72 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        return Result();
    }

    public bool get_IsOpen()
    {
        return Result();
    }

    public bool get_IsSpoiler()
    {
        return Result();
    }

    public int get_StoryId()
    {
        return Result();
    }

    public StoryType get_StoryType()
    {
        return Result();
    }

    public long get_UserId()
    {
        return Result();
    }

    public string get_UserName()
    {
        return Result();
    }

    public void set_Comment(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsOpen(bool value)
    {
        return;
    }

    public void set_IsSpoiler(bool value)
    {
        return;
    }

    public void set_StoryId(int value)
    {
        return;
    }

    public void set_StoryType(StoryType value)
    {
        return;
    }

    public void set_UserId(long value)
    {
        return;
    }

    public void set_UserName(string value)
    {
        TailCall(Unresolved);
    }

}
