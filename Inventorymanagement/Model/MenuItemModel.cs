using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventorymanagement.Model
{
    public class MenuItemModel
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public int? ParentId { get; set; }
        public string FormName { get; set; }
        public int DisplayOrder { get; set; }

    }
}
