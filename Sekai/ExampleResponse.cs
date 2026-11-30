// Sekai.ExampleResponse
namespace Sekai;

class ExampleResponse
{
    public ExampleResponse()
    {
        TailCall(System.Object..ctor);
    }

    public ulong get_Date()
    {
        return Result();
    }

    public uint get_Id()
    {
        return Result();
    }

    public uint get_Seq()
    {
        return Result();
    }

    public string get_Text()
    {
        return Result();
    }

    public void set_Date(ulong value)
    {
        return;
    }

    public void set_Id(uint value)
    {
        return;
    }

    public void set_Seq(uint value)
    {
        return;
    }

    public void set_Text(string value)
    {
        TailCall(Unresolved);
    }

}
