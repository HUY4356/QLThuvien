using System.Collections.Generic;

namespace QLThuvien.Models
{
    public class CategoryListVm
    {
        public IEnumerable<DanhMucSach> Items { get; set; } = new List<DanhMucSach>();

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int Total { get; set; } = 0;

        public int? NhomId { get; set; }
        public string? Q { get; set; }

        public int TotalPages => (Total + PageSize - 1) / PageSize;
    }
}
