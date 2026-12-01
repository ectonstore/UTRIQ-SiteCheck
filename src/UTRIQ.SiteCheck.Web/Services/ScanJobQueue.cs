using System.Threading.Channels;

namespace UTRIQ.SiteCheck.Web.Services;

public sealed class ScanJobQueue
{
    private readonly Channel<Guid> _jobs = Channel.CreateBounded<Guid>(
        new BoundedChannelOptions(20)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait
        });
    public bool TryEnqueue(Guid id) => _jobs.Writer.TryWrite(id);
    public IAsyncEnumerable<Guid> ReadAllAsync(CancellationToken token) => _jobs.Reader.ReadAllAsync(token);
}
