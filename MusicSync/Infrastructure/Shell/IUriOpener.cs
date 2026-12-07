namespace MusicSync.Infrastructure.Shell;

public interface IUriOpener
{
    bool TryOpen(Uri target);
}