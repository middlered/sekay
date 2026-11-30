// Sekai.Mysekai.CheckGCAllocScope
namespace Sekai.Mysekai;

class CheckGCAllocScope
{
    public CheckGCAllocScope()
    {
        TailCall(System.Object..ctor);
    }

    public static CheckGCAllocScope Create(string name)
    {
        return Result();
    }

    public void Dispose()
    {
        return;
    }

}
