// Sekai.Mysekai.FenceController
namespace Sekai.Mysekai;

class FenceController
{
    public FenceController(FenceConnectData connectData, FenceView view)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Connect()
    {
        if (x0 == 0) goto B22;
        Mysekai.FenceView.HideAll(/* … */);
        Mysekai.FenceController.<ConnectCenter>g__CanShowPole|5_0(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        Mysekai.FenceController.ConnectRight(/* … */);
        Mysekai.FenceController.ConnectLeft(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B22:
        UnresolvedCall();
    }

    private void ConnectCenter()
    {
        // Generated implementations: 1, 148 bytes total.
        Mysekai.FenceController.<ConnectCenter>g__CanShowPole|5_0(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B3:
        UnresolvedCall();
    }

    private void ConnectCenterDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectCenterUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectLeft()
    {
        if (x0 == 0) goto B10;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B10;
        _ = Mysekai.FenceConnectData.Direction;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B10;
        _ = Mysekai.FenceConnectData.Direction;
        // cmp w0, #3
        if (ArmCondition.NE) goto B18;

    B15:
        if (x0 == 0) goto B10;
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowLeftShortWing(/* … */);
        if (x20 != 0) goto B9;
        goto B10;

    B18:
        if (x0 == 0) goto B10;
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowLeftShortWing(/* … */);
        if (x20 == 0) goto B10;

    B9:
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B10:
        UnresolvedCall();
    }

    private void ConnectLeftDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectLeftUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectRight()
    {
        if (x0 == 0) goto B10;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B10;
        _ = Mysekai.FenceConnectData.Direction;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B10;
        _ = Mysekai.FenceConnectData.Direction;
        // cmp w0, #3
        if (ArmCondition.NE) goto B18;

    B15:
        if (x0 == 0) goto B10;
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowRightShortWing(/* … */);
        if (x20 != 0) goto B9;
        goto B10;

    B18:
        if (x0 == 0) goto B10;
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowRightShortWing(/* … */);
        if (x20 == 0) goto B10;

    B9:
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B10:
        UnresolvedCall();
    }

    private void ConnectRightDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectRightUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private bool ShowLeftShortWing()
    {
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool ShowRightShortWing()
    {
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnect(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void UpdateConnectData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FenceConnectData.Update);

    B2:
        UnresolvedCall();
    }

}
