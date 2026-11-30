// Sekai.FrontUISettings
namespace Sekai;

class FrontUISettings
{
    public FrontUISettings()
    {
        TailCall(System.Object..ctor);
    }

    public List<string> get_BundleNameList()
    {
        return Result();
    }

    private void set_BundleNameList(List<string> value)
    {
        TailCall(Unresolved);
    }

}
