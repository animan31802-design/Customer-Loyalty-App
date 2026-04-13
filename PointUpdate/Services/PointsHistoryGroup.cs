using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PointUpdate.Models;

namespace PointUpdate.Services
{
    public class PointsHistoryGroup : ObservableCollection<PointsHistory>
    {
        public string GroupTitle { get; set; }

        public PointsHistoryGroup(string title, IEnumerable<PointsHistory> items) : base(items)
        {
            GroupTitle = title;
        }
    }

}
