using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.Status
{
    public sealed record StatusName
    {
        public const int MAX_LENGTH = 50;
        public const int MIN_LENGTH = 5;

        public string Value { get; }

        /// <summary>
        /// Конструктор использует EFC
        /// </summary>
        /// <param name="value"></param>
        internal StatusName(string value) { Value = value; }

        public static StatusName Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Значение '{nameof(StatusName)}' было пустым!"));
            GuardException.Against.That(value.Length <= MAX_LENGTH, $"Максимально допустимая длина '{nameof(StatusName)}' = {MAX_LENGTH}!");
            GuardException.Against.That(value.Length >= MIN_LENGTH, $"Минимально допустимая длина '{nameof(StatusName)}' = {MIN_LENGTH}!");

            return new StatusName(value);
        }

        public static implicit operator string(StatusName statusName) => statusName.Value;
    }
}
