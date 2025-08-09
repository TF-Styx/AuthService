using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.Role
{
    public readonly record struct IdRole
    {
        public int Value { get; }

        internal IdRole(int value) { Value = value; }

        public static IdRole Create(int value)
        {
            GuardException.Against.That(value <= 0, () => new ArgumentException($"Значение '{nameof(IdRole)}' должно быть больше нуля!"));

            return new IdRole(value);
        }

        public static implicit operator int(IdRole idRole) => idRole.Value;
    }
}
