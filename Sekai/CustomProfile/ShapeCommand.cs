// Sekai.CustomProfile.ShapeCommand
namespace Sekai.CustomProfile;

class ShapeCommand
{
    public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        _ = CustomProfile.ColorShapeContentViewBase.MainAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineSize;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ShapeCommand(ColorShapeContentViewBase content, GenerateShapeData prevData, GenerateShapeData newData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Dispose()
    {
        return;
    }

    public override void Execute()
    {
        return;
    }

    public override void Redo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ColorShapeContentViewBase.Refresh);

    B5:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ColorShapeContentViewBase.Refresh);

    B5:
        UnresolvedCall();
    }

}
