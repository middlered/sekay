// Sekai.CharacterArchiveAreaTalkLockSubWindowDialog
namespace Sekai;

class CharacterArchiveAreaTalkLockSubWindowDialog
{
    public CharacterArchiveAreaTalkLockSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(CharacterArchiveAreaTalkCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B30;
        goto B27;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B27;

    B30:
        if (x22 == 0) goto B32;
        _ = System.Environment.NewLine;
        System.String.Replace(/* … */);
        System.String.Format(/* … */);
        if (x21 != 0) goto B10;
        goto B27;

    B32:
        System.String.Format(/* … */);
        if (x21 == 0) goto B27;

    B10:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterArea(/* … */);
        if (x8 == 0) goto B27;
        // cmp w8, #0
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        AreaUtility.GetAreaName(/* … */);
        if (x22 == 0) goto B27;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B16:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.GetFormat(/* … */);
        // cmp w26, #1
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B27;
        goto B40;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B27;
        System.String.Concat(/* … */);
        if (x19 == 0) goto B27;

    B40:
        TailJumpIndirect(x3);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

}
