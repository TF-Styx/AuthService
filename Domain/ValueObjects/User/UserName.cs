using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.User
{
    public sealed record UserName
    {
        public const int MAX_LENGTH = 100;
        public const int MIN_LENGTH = 2;

        public string Value { get; }

        internal UserName(string value) { Value = value; }

        public static UserName Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Значение '{nameof(UserName)}' было пустым!"));
            GuardException.Against.That(value.Length >= MAX_LENGTH, $"Максимально допустимая длина '{nameof(UserName)}' = {MAX_LENGTH}!");
            GuardException.Against.That(value.Length <= MIN_LENGTH, $"Минимально допустимая длина '{nameof(UserName)}' = {MIN_LENGTH}!");

            var trimmedUserName = value.Trim();

            return new UserName(trimmedUserName);
        }

        public static implicit operator string(UserName name) => name.Value;
        public override string ToString() => Value;
    }
}
