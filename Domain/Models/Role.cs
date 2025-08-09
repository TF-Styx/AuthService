using Domain.Primitives;
using Domain.ValueObjects.Role;

namespace Domain.Models
{
    public class Role : Entity<IdRole>
    {
        private Role() { }

        public RoleName Name { get; private set; } = null!;

        private Role(IdRole id, RoleName name) { Id = id; Name = name; }

        public static Role Create(string name)
        {
            var roleName = RoleName.Create(name);

            return new Role(default, roleName);
        }
    }
}
