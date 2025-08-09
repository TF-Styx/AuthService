using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.Status
{
    public readonly record struct IdStatus
    {
        public int Value { get; }

        internal IdStatus(int value) { Value = value; }

        public static IdStatus Create(int value)
        {
            GuardException.Against.That(value <= 0, () => new ArgumentException($"Значение '{nameof(IdStatus)}' должно быть больше нуля!"));

            return new IdStatus(value);
        }

        public static implicit operator int(IdStatus idRole) => idRole.Value;
    }
}
