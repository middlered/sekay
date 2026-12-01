// Sekai.Mysekai.MySekaiCommonNoticeViewData
namespace Sekai.Mysekai;

class MySekaiCommonNoticeViewData
{
    public MySekaiCommonNoticeViewData()
    {
        TailCall(Sekai.Mysekai.NoticeViewDataBase..ctor);
    }

    public string get_AtlasName()
    {
        return Result();
    }

    public string get_ImageAssetBundleName()
    {
        return Result();
    }

    public ColorEntry get_ImageColor()
    {
        return Result();
    }

    public string get_ImageResourceName()
    {
        return Result();
    }

    public Vector2 get_ImageSize()
    {
        return Result();
    }

    public MysekaiNoticeType get_NoticeType()
    {
        return Result();
    }

    public string get_SeName()
    {
        return Result();
    }

    public ColorEntry get_TextColor()
    {
        return Result();
    }

    public void set_AtlasName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ImageAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ImageColor(ColorEntry value)
    {
        return;
    }

    public void set_ImageResourceName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ImageSize(Vector2 value)
    {
        return;
    }

    public void set_NoticeType(MysekaiNoticeType value)
    {
        return;
    }

    public void set_SeName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_TextColor(ColorEntry value)
    {
        return;
    }

}
