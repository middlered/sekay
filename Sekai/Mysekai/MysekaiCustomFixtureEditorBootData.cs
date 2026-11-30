// Sekai.Mysekai.MysekaiCustomFixtureEditorBootData
namespace Sekai.Mysekai;

class MysekaiCustomFixtureEditorBootData
{
    public MysekaiCustomFixtureEditorBootData(CustomFixtureOrnamentData customFixtureOrnamentData, Action<FixtureSelectorEventData> onSelectFixture, Action onClose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x22 == 0) goto B17;
        if (x23 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        _ = UserResource.ResourceType;
        UnresolvedCall();
        if (x23 == 0) goto B16;

    B7:
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        if (x23 == 0) goto B16;

    B9:
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        if (x23 == 0) goto B16;

    B12:
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        if (x1 == 0) goto B15;
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        UnresolvedCall();
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Action get_OnClose()
    {
        return Result();
    }

    public Action<FixtureSelectorEventData> get_OnSelectFixture()
    {
        return Result();
    }

    private void set_OnClose(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_OnSelectFixture(Action<FixtureSelectorEventData> value)
    {
        TailCall(Unresolved);
    }

}
