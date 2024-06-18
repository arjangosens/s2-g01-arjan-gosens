using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class Pagination
    {
        public int TotalItems { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);

        public Pagination(int totalItems, int itemsPerPage)
        {
            TotalItems = totalItems;
            ItemsPerPage = itemsPerPage;
        }
    }
}
