using Domain.Exceptions.Guard;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects.User
{
    public sealed record Mail
    {
        public string Value { get; }

        internal Mail(string value) { Value = value; }
        private static readonly Regex AllowedCharsRegex = new(@"^[^@\s]+@[^@\s]+.[^@\s]+$");

        public static Mail Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Поле  было пустым!"));
            GuardException.Against.That(!AllowedCharsRegex.IsMatch(value), $"'{nameof(Mail)}' содержит недопустимые символы!");

            return new Mail(value);
        }

        public static implicit operator string(Mail mail) => mail.Value;
        public override string ToString() => Value;
    }
}
