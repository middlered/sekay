// Sekai.Mysekai.TreeFixtureDitherManagerModel
namespace Sekai.Mysekai;

class TreeFixtureDitherManagerModel
{
    public TreeFixtureDitherManagerModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public FieldCamera get_FieldCamera()
    {
        return Result();
    }

    public MysekaiGraphicsConfig get_GraphicsConfig()
    {
        return Result();
    }

    public void set_FieldCamera(FieldCamera value)
    {
        TailCall(Unresolved);
    }

    public void set_GraphicsConfig(MysekaiGraphicsConfig value)
    {
        TailCall(Unresolved);
    }

}
