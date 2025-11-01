using System.Collections.Concurrent;
using IpBlocker.Helper;
using IpBlocker.Models;

namespace IpBlocker.Repositories;

public class LogRepository : ILogRepository
{
    private readonly ConcurrentBag<BlockedAttemptLog> _logs = new();

    public void AddLog(BlockedAttemptLog log)
    {
        _logs.Add(log);
    }

    public PaginatedResponse<BlockedAttemptLog> GetAllLogs(Pagination pagination)
    {
        var allLogs = _logs.ToList();
        
        var paginatedLogs = allLogs
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        return new PaginatedResponse<BlockedAttemptLog>(paginatedLogs, allLogs.Count);
    }
}
