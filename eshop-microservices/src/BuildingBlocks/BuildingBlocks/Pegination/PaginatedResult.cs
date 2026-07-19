namespace BuildingBlocks.Pegination;

public class PaginatedResult<TEntitty>
    (int pageIndex, int pageSize, long count, IEnumerable<TEntitty> data)
    where TEntitty : class
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public long Count { get; } = count;
    public IEnumerable<TEntitty> Data { get; } = data;
}
