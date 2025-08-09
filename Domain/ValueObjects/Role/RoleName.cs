using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.Role
{
    public sealed record RoleName
    {
        public const int MAX_LENGTH = 50;
        public const int MIN_LENGTH = 5;

        public string Value { get; }

        /// <summary>
        /// Конструктор использует EFC
        /// </summary>
        /// <param name="value"></param>
        internal RoleName(string value) { Value = value; }

        public static RoleName Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Значение '{nameof(RoleName)}' было пустым!"));
            GuardException.Against.That(value.Length <= MAX_LENGTH, $"Максимально допустимая длина '{nameof(RoleName)}' = {MAX_LENGTH}!");
            GuardException.Against.That(value.Length >= MIN_LENGTH, $"Минимально допустимая длина '{nameof(RoleName)}' = {MIN_LENGTH}!");

            return new RoleName(value);
        }

        public static implicit operator string(RoleName roleName) => roleName.Value;
    }
}
