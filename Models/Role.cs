using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace EduPath.Models
{
    /// <summary>
    /// Identity role. Inherits from IdentityRole&lt;int&gt; so Identity can manage roles.
    /// </summary>
    public class Role : IdentityRole<int>
    {
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
