using Domain.Enums;
using Domain.Events;
using Domain.Primitives;
using Domain.ValueObjects.Role;
using Domain.ValueObjects.Status;
using Domain.ValueObjects.User;

namespace Domain.Models
{
    public sealed class User : AggregateRoot<Guid>
    {
        public Login Login { get; private set; } = null!;
        public UserName UserName { get; private set; } = null!;
        public HashPassword HashPassword { get; private set; } = null!;
        public Mail Mail { get; private set; } = null!;
        public DateTime DateRegistration {  get; private set; }
        public DateTime? DateEntry {  get; private set; }
        public DateTime DateUpdate {  get; private set; }

        public IdRole IdRole { get; private set; }
        public IdStatus IdStatus { get; private set; }

        public Role Role { get; private set; } = null!;
        public Status Status { get; private set; } = null!;


        private User() { }

        private User(Guid id, Login login, UserName userName, HashPassword hashPassword, Mail mail, IdRole idRole) : base(id)
        {
            Login = login;
            UserName = userName;
            HashPassword = hashPassword;
            Mail = mail;
            IdRole = idRole;
            
            DateRegistration = DateTime.UtcNow;
            DateUpdate = DateTime.UtcNow;

            IdStatus = IdStatus.Create((int)StatusAccount.Active);
            IdRole = idRole;
        }

        public static User Create(string login, string userName, string hashPassword, string mail, int idRole)
        {
            var loginVO = Login.Create(login);
            var userNameVO = UserName.Create(userName);
            var hashPasswordVO = HashPassword.Create(hashPassword);
            var mailVO = Mail.Create(mail);
            var idRoleVO = IdRole.Create(idRole);

            var user = new User(Guid.NewGuid(), loginVO, userNameVO, hashPasswordVO, mailVO, idRoleVO);

            user.AddEvent(new UserCreatedEvent(Guid.NewGuid(), DateTime.UtcNow, user.Id, user.Mail));

            return user;
        }

        public void ChangeUserName(string userName)
        {
            if (userName != UserName.Value)
            {
                var userNameVO = UserName.Create(userName);

                UpdateDate();

                AddEvent(new UserChangedUserNameEvent(Guid.NewGuid(), DateTime.UtcNow, Id, UserName, userNameVO));

                UserName = userNameVO;
            }
        }

        public void ChangePassword(string password)
        {
            var passwordVO = HashPassword.Create(password);

            HashPassword = passwordVO;

            UpdateDate();

            AddEvent(new UserChangedUserPasswordEvent(Guid.NewGuid(), DateTime.UtcNow, Id));
        }

        public void UpdateDateEntry() => DateEntry = DateTime.UtcNow;
        private void UpdateDate() => DateUpdate = DateTime.UtcNow;
    }
}
