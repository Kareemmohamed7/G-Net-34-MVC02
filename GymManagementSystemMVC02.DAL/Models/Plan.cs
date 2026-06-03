using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemMVC02.DAL.Models
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = null;
        public string Description { get; set; } = null!;

    }
}
