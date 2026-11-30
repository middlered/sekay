// Sekai.Mysekai.NoticeViewDataBase
namespace Sekai.Mysekai;

class NoticeViewDataBase
{
    public NoticeViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public string get_Description()
    {
        return Result();
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public float get_NoticeDuration()
    {
        return Result();
    }

    public void set_Description(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsPlaying(bool value)
    {
        return;
    }

    public void set_NoticeDuration(float value)
    {
        return;
    }

}
