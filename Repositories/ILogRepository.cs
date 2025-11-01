using IpBlocker.Helper;
using IpBlocker.Models;

namespace IpBlocker.Repositories;

public interface ILogRepository
{
     void AddLog(BlockedAttemptLog log);
    PaginatedResponse<BlockedAttemptLog> GetAllLogs(Pagination pagination);
}
