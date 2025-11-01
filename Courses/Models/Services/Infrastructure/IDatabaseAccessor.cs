using System.Data;

namespace Courses.Models.Services.Infrastructure
{
    public interface IDatabaseAccessor
    {
       Task<DataSet> QueryAsync(FormattableString query);
    }
}
