// Sekai.Mysekai.HUD.Grid2DBase
namespace Sekai.Mysekai.HUD;

class Grid2DBase
{
    protected Grid2DBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Setup(Grid2DModel model, MysekaiGridSettings settings)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B2;
        CallConstructor<Mysekai.HUD.Grid2DIndex>(/* … */);
        CallConstructor<Mysekai.HUD.Grid2DIndex>(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected Vector3 get_MaxPosition()
    {
        return Result();
    }

    protected Vector3 get_MinPosition()
    {
        return Result();
    }

    protected Grid2DModel get_Model()
    {
        return Result();
    }

    protected MysekaiGridSettings get_Settings()
    {
        return Result();
    }

    private void set_MaxPosition(Vector3 value)
    {
        return;
    }

    private void set_MinPosition(Vector3 value)
    {
        return;
    }

    private void set_Model(Grid2DModel value)
    {
        TailCall(Unresolved);
    }

    private void set_Settings(MysekaiGridSettings value)
    {
        TailCall(Unresolved);
    }

}
