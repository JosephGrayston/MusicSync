namespace MusicSync.Infrastructure.Shell;

public interface IUriOpener
{
    bool TryOpen(string target);
}
