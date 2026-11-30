// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>
{
    static ScreenshotCaptureSiteModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected ScreenshotCaptureSiteModel(T siteController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public virtual void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    public bool GetPlayerVisible()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.get_IsVisible);

    B2:
        UnresolvedCall();
    }

    private HashSet<string> GetVisibleOtherUserIdList()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        goto B13;

    B12:
        if (x20 == 0) goto B42;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.IsMine;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.IsVisible;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B44;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B32:
        if (x21 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x20 != 0) goto B47;
        return Result();

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Restore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        Mysekai.PlayerAvatarView.ForceSetPosition(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        Mysekai.PlayerAvatarView.set_Rotation(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>.RestoreOtherPlayerVisible(/* … */);
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureSiteModel<__Il2CppFullySharedGenericType>.RestorePlayer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.FieldCamera.ChangeState(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void RestoreOtherPlayerVisible(HashSet<string> initialVisibleIdList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        goto B13;

    B12:
        if (x20 == 0) goto B42;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.IsMine;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B44;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        goto B12;

    B32:
        if (x20 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x19 != 0) goto B47;
        return;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B40;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RestorePlayer()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B3;
        // cmp w21, #0
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B3;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetDitherValue);

    B3:
        UnresolvedCall();
    }

    private void SetOtherPlayerVisible(HashSet<string> visibleIdList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        goto B13;

    B12:
        if (x20 == 0) goto B42;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.IsMine;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B44;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        goto B12;

    B32:
        if (x20 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x19 != 0) goto B47;
        return;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B40;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetPlayer()
    {
        UnresolvedCall();
        if (x0 == 0) goto B9;
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        if (x20 == 0) goto B9;

    B5:
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetDitherValue);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B9:
        UnresolvedCall();
    }

    public void SetPlayerVisible(bool isVisible)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetVisible);

    B2:
        UnresolvedCall();
    }

    public UniTask<bool> SetupAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int get_SiteId()
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
