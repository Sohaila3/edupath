using Microsoft.AspNetCore.Identity;
using System;

namespace EduPath.Models
{
    /// <summary>
    /// Identity application user. Inherits from IdentityUser&lt;int&gt; to let EF Identity manage hashing/salting.
    /// </summary>
    public class User : IdentityUser<int>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
