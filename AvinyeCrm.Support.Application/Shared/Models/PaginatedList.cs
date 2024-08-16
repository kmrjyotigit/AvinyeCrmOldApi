



namespace AvinyeCrm.Support.Application.Shared.Models
{
    public class PaginatedList<T>
    {
        public int CurrentPage { get; }
        public int PageSize { get; }
        public int TotalRecord { get; }
        public int PageCount { get; }
        public List<T> Items { get; } = new List<T>();
        public bool HasPerviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < PageCount;

        public PaginatedList(int currentPage, int pageSize, int count, List<T> items)
        {
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalRecord = count;
            PageCount = (int)Math.Ceiling(count / (double)pageSize);
            Items = items;
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> query, int currentPage, int pageSize,long counts,
            CancellationToken cancellationToken)
        {
            // if(dbStatus == 0) // Mongo DB
            // {
                int count = Convert.ToInt32(counts);
                //int count = 10;
                var items =  query.ToList();
              //  var items =  query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
                return new PaginatedList<T>(currentPage, pageSize, count, items);
            // }
            // else
            // {
            //     int count = await query.CountAsync();
            //     //int count = 10;
            //     var items = await query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            //     return new PaginatedList<T>(currentPage, pageSize, count, items);
            // }


           
        }
    }
}
