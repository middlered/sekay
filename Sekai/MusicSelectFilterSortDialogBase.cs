// Sekai.MusicSelectFilterSortDialogBase
namespace Sekai;

class MusicSelectFilterSortDialogBase
{
    public MusicSelectFilterSortDialogBase()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public MusicSelectFilterSortDialogBase.SettingData get_SettingResult()
    {
        return Result();
    }

}
