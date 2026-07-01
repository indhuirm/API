using FastApi;

internal class MySingletonService : ISingletonGuidService
{
    private readonly Guid _guid = Guid.NewGuid();
    public Guid GetGuid() => _guid;
}