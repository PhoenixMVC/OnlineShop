using Phoenix.Entities;
using System.Collections.Generic;

namespace Phoenix.Entities
{
    public class AllRoute : BaseEntity<int>
    {
        public string Path { get; set; }

        public bool ShowAdmin { get; set; } = false;
        public string? ShowAdminDescription { get; set; }

        public bool AllowAuthorizedUser { get; set; }

        public virtual ICollection<RoleAuthorizedRoute> RoleAuthorizedRoutes { get; set; } 
            = new HashSet<RoleAuthorizedRoute>();

        public virtual ICollection<UserAuthorizedRoute> UserAuthorizedRoutes { get; set; } 
            = new HashSet<UserAuthorizedRoute>();

    }
}

