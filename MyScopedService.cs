
using System;

using FastApi;

public class MyScopedService : IScopedGuidService
{
    private readonly Guid _guid = Guid.NewGuid();
    public Guid GetGuid() => _guid;

}