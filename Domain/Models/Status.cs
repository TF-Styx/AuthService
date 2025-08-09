using Domain.Primitives;
using Domain.ValueObjects.Status;

namespace Domain.Models
{
    public class Status : Entity<IdStatus>
    {
        private Status() { }

        public StatusName Name { get; private set; } = null!;

        private Status(IdStatus id, StatusName name) { Id = id; Name = name; }

        public static Status Create(string name)
        {
            var statusName = StatusName.Create(name);

            return new Status(default, statusName);
        }
    }
}
