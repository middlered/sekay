// Sekai.CDCParam
namespace Sekai;

class CDCParam
{
    public CDCParam()
    {
        TailCall(System.Object..ctor);
    }

    public void Execute()
    {
        SGE.SSS.Anatomia.GetString(/* … */);
        UnresolvedCall();
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        SGE.SSS.Anatomia.GetString(/* … */);
        UnresolvedCall();
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        return;
    }

    public string get_Acs()
    {
        return Result();
    }

    public bool get_Hig()
    {
        return Result();
    }

    public string get_Ics()
    {
        return Result();
    }

    public bool get_Ida()
    {
        return Result();
    }

    public bool get_Ijb()
    {
        return Result();
    }

    public bool get_Imu()
    {
        return Result();
    }

    public bool get_Ir()
    {
        return Result();
    }

    public string get_Msl()
    {
        return Result();
    }

    public bool get_Per()
    {
        return Result();
    }

    private void set_Acs(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Hig(bool value)
    {
        return;
    }

    private void set_Ics(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Ida(bool value)
    {
        return;
    }

    private void set_Ijb(bool value)
    {
        return;
    }

    private void set_Imu(bool value)
    {
        return;
    }

    private void set_Ir(bool value)
    {
        return;
    }

    private void set_Msl(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Per(bool value)
    {
        return;
    }

}
