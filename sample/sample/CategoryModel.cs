using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    internal class CategoryModel
    {
        public int categoryId { get; set; }
        public string categoryName { get; set; } = string.Empty;
        public string categooryImageLogo { get; set; } = string.Empty;

        public Nullable<DateTime> createDate { get; set; }
    }
}
