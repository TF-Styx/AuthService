using Domain.Exceptions.Guard;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects.User
{
    public sealed record Login
    {
        public const int MAX_LENGTH = 50;
        public const int MIN_LENGTH = 2;

        public string Value { get; }

        private static readonly Regex AllowedCharsRegex = new("^[a-zA-Z0-9_]+$");

        internal Login(string value) { Value = value; }

        public static Login Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Поле  было пустым!"));
            GuardException.Against.That(value.Length >= MAX_LENGTH, $"Максимально допустимая длина '{nameof(Login)}' = {MAX_LENGTH}!");
            GuardException.Against.That(value.Length <= MIN_LENGTH, $"Минимально допустимая длина '{nameof(Login)}' = {MIN_LENGTH}!");
            GuardException.Against.That(!AllowedCharsRegex.IsMatch(value), $"'{nameof(Login)}' содержит недопустимые символы!");

            return new Login(value);
        }

        public static implicit operator string(Login login) => login.Value;
        public override string ToString() => Value;
    }
}
